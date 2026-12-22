using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using NAAD.Core.Logging;
using UnityGoogleDrive;

namespace NAAD.Services.CloudSave
{
    /// <summary>
    /// Google Drive cloud-save provider (com.elringus.unitygoogledrive).
    ///
    /// Saves are stored as JSON files inside a dedicated NAAD folder in the
    /// user's Drive so players can see/manage them. Remote data is a
    /// backup/restore convenience only — Supabase remains authoritative for
    /// all game state (see AGENTS.md trust model).
    ///
    /// Requires one-time OAuth setup: Edit → Settings → Google Drive.
    /// </summary>
    public sealed class GoogleDriveCloudSaveProvider : ICloudSaveProvider
    {
        private const string SaveFolderName = "NAIJA_AFTER_DARK_SAVES";
        private const string FilePrefix = "naad_save_";
        private const string JsonMime = "application/json";

        private readonly INAADLogger _log;
        private string? _saveFolderId;

        public GoogleDriveCloudSaveProvider(INAADLogger log)
        {
            _log = log;
        }

        public async Task<bool> IsAvailableAsync()
        {
            try
            {
                // Probes auth + connectivity. The package triggers its OAuth
                // flow automatically on first request when needed.
                await GoogleDriveAbout.Get().Send();
                return true;
            }
            catch (Exception e)
            {
                _log.Warn("CloudSave", $"Google Drive unavailable: {e.Message}");
                return false;
            }
        }

        public async Task<string?> UploadSaveAsync(string saveId, string json)
        {
            try
            {
                var folderId = await GetOrCreateSaveFolderAsync();
                var bytes = Encoding.UTF8.GetBytes(json);

                var existing = await FindSaveFileAsync(saveId);
                if (existing != null)
                {
                    existing.Content = bytes;
                    existing.Name = FileName(saveId);
                    var update = GoogleDriveFiles.Update(existing);
                    update.Fields = new List<string> { "id", "name", "modifiedTime" };
                    var updated = await update.Send();
                    _log.Info("CloudSave", $"Updated remote save '{saveId}'");
                    return updated?.Id;
                }

                var file = new UnityGoogleDrive.Data.File
                {
                    Name = FileName(saveId),
                    Content = bytes,
                    MimeType = JsonMime,
                    Parents = new List<string> { folderId }
                };
                var create = GoogleDriveFiles.Create(file);
                create.Fields = new List<string> { "id", "name", "createdTime" };
                var created = await create.Send();
                _log.Info("CloudSave", $"Uploaded remote save '{saveId}'");
                return created?.Id;
            }
            catch (Exception e)
            {
                _log.Error("CloudSave", $"Upload failed for '{saveId}': {e.Message}");
                return null;
            }
        }

        public async Task<string?> DownloadSaveAsync(string saveId)
        {
            try
            {
                var file = await FindSaveFileAsync(saveId);
                if (file == null) return null;

                var downloaded = await GoogleDriveFiles.Download(file.Id).Send();
                if (downloaded?.Content == null) return null;

                _log.Info("CloudSave", $"Downloaded remote save '{saveId}'");
                return Encoding.UTF8.GetString(downloaded.Content);
            }
            catch (Exception e)
            {
                _log.Error("CloudSave", $"Download failed for '{saveId}': {e.Message}");
                return null;
            }
        }

        public async Task<string[]> ListSavesAsync()
        {
            try
            {
                var folderId = await GetOrCreateSaveFolderAsync();
                var list = GoogleDriveFiles.List();
                list.Q = $"'{folderId}' in parents and name contains '{FilePrefix}' and trashed = false";
                list.Fields = new List<string> { "files(id,name,modifiedTime)" };
                var result = await list.Send();

                var names = new List<string>();
                if (result?.Files != null)
                {
                    foreach (var f in result.Files)
                    {
                        if (!string.IsNullOrEmpty(f.Name) &&
                            f.Name.StartsWith(FilePrefix, StringComparison.OrdinalIgnoreCase))
                        {
                            names.Add(f.Name.Substring(FilePrefix.Length));
                        }
                    }
                }
                return names.ToArray();
            }
            catch (Exception e)
            {
                _log.Warn("CloudSave", $"List saves failed: {e.Message}");
                return Array.Empty<string>();
            }
        }

        private async Task<string> GetOrCreateSaveFolderAsync()
        {
            if (!string.IsNullOrEmpty(_saveFolderId)) return _saveFolderId;

            var list = GoogleDriveFiles.List();
            list.Q = $"name = '{SaveFolderName}' and mimeType = 'application/vnd.google-apps.folder' and trashed = false";
            list.Fields = new List<string> { "files(id,name)" };
            var result = await list.Send();

            if (result?.Files != null && result.Files.Count > 0)
            {
                _saveFolderId = result.Files[0].Id;
                return _saveFolderId;
            }

            var folder = new UnityGoogleDrive.Data.File
            {
                Name = SaveFolderName,
                MimeType = "application/vnd.google-apps.folder"
            };
            var create = GoogleDriveFiles.Create(folder);
            create.Fields = new List<string> { "id" };
            var created = await create.Send();
            _saveFolderId = created?.Id
                ?? throw new InvalidOperationException("Failed to create Drive save folder");
            return _saveFolderId;
        }

        private async Task<UnityGoogleDrive.Data.File?> FindSaveFileAsync(string saveId)
        {
            var folderId = await GetOrCreateSaveFolderAsync();
            var list = GoogleDriveFiles.List();
            list.Q = $"'{folderId}' in parents and name = '{FileName(saveId)}' and trashed = false";
            list.Fields = new List<string> { "files(id,name)" };
            var result = await list.Send();
            return result?.Files != null && result.Files.Count > 0 ? result.Files[0] : null;
        }

        private static string FileName(string saveId) => $"{FilePrefix}{saveId}.json";
    }
}
