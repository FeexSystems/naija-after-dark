using System.Threading.Tasks;

namespace NAAD.Services.CloudSave
{
    /// <summary>
    /// Provider-agnostic cloud save contract. Implementations must treat cloud
    /// data as a player-owned backup/restore convenience — never authoritative
    /// over Supabase world state (see AGENTS.md trust model).
    /// </summary>
    public interface ICloudSaveProvider
    {
        /// <summary>True when the provider can reach the user's cloud storage.</summary>
        Task<bool> IsAvailableAsync();

        /// <summary>
        /// Upload a serialized save payload.
        /// </summary>
        /// <param name="saveId">Stable slot name, e.g. "slot1" or "auto".</param>
        /// <param name="json">Serialized save JSON.</param>
        /// <returns>Remote file id when available, else null.</returns>
        Task<string?> UploadSaveAsync(string saveId, string json);

        /// <summary>
        /// Download a previously uploaded save payload.
        /// </summary>
        /// <returns>Save JSON, or null when no remote save exists.</returns>
        Task<string?> DownloadSaveAsync(string saveId);

        /// <summary>List remote save slots known to this provider.</summary>
        Task<string[]> ListSavesAsync();
    }
}
