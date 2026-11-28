# Llamafile Integration for NAAD

## Overview

NAAD will use **Mozilla.ai Llamafile** for local LLM inference, replacing the previous LLMUnity/LlamaLib solution. Llamafile runs as a standalone executable that exposes an HTTP API compatible with OpenAI's API.

## Model Selection

### Primary Model: Qwen3.5-0.8B-Q8_0
- **Size**: 1.6 GB
- **License**: Apache 2.0
- **Download**: https://huggingface.co/mozilla-ai/llamafile_0.10/resolve/main/Qwen3.5-0.8B-Q8_0.llamafile
- **Performance**: ~8 tokens/sec on Raspberry Pi 5, much faster on desktop
- **Capabilities**: Text generation, image understanding (multimodal)

### Alternative Models (if more power needed)
| Model | Size | Use Case |
|-------|------|----------|
| Qwen3.5-2B-Q8_0 | 3.2 GB | Better quality, still lightweight |
| Qwen3.5-4B-Q5_K_S | 4.1 GB | Desktop/mobile balance |
| Qwen3.5-9B-Q5_K_S | 7.4 GB | High quality, desktop only |
| gpt-oss-20b-mxfp4 | 12 GB | Large model, powerful hardware |

## Architecture

### Process Flow
```
Unity Game (C#)
    ↓
HTTP Request (OpenAI-compatible API)
    ↓
Llamafile Server (localhost:8080)
    ↓
Qwen3.5-0.8B Model (local inference)
    ↓
HTTP Response (JSON)
    ↓
Unity Game (C#)
```

### API Endpoint
- **Base URL**: `http://localhost:8080/v1`
- **Authentication**: `Bearer no-key` (no key required for local)
- **Compatibility**: OpenAI Chat Completions API
- **Also supports**: Anthropic Messages API

## Implementation Plan

### Phase 1: Download and Setup Llamafile

1. **Download the model**:
   ```bash
   # Windows
   curl -L -o Qwen3.5-0.8B-Q8_0.llamafile.exe https://huggingface.co/mozilla-ai/llamafile_0.10/resolve/main/Qwen3.5-0.8B-Q8_0.llamafile
   
   # macOS/Linux
   curl -L -o Qwen3.5-0.8B-Q8_0.llamafile https://huggingface.co/mozilla-ai/llamafile_0.10/resolve/main/Qwen3.5-0.8B-Q8_0.llamafile
   chmod +x Qwen3.5-0.8B-Q8_0.llamafile
   ```

2. **Store in project** (recommended location):
   ```
   game/unity/Assets/StreamingAssets/LLM/Qwen3.5-0.8B-Q8_0.llamafile.exe
   ```

3. **Test manually**:
   ```bash
   ./Qwen3.5-0.8B-Q8_0.llamafile.exe --server --nobrowser
   ```

### Phase 2: Unity Integration

Create a new C# script for Llamafile integration:

```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace NAAD.AI
{
    /// <summary>
    /// Llamafile client for local LLM inference via HTTP API.
    /// </summary>
    public class LlamafileClient : MonoBehaviour
    {
        [Header("Server Configuration")]
        [SerializeField] private string baseUrl = "http://localhost:8080/v1";
        [SerializeField] private string apiKey = "no-key";
        [SerializeField] private string model = "LLaMA_CPP";
        
        [Header("Process Management")]
        [SerializeField] private string llamafilePath = "";
        private System.Diagnostics.Process llamafileProcess;
        
        /// <summary>
        /// Start the llamafile server process.
        /// </summary>
        public async Task StartServer()
        {
            if (string.IsNullOrEmpty(llamafilePath))
            {
                Debug.LogError("[LlamafileClient] No llamafile path specified");
                return;
            }
            
            try
            {
                llamafileProcess = new System.Diagnostics.Process
                {
                    StartInfo = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = llamafilePath,
                        Arguments = "--server --nobrowser",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    }
                };
                
                llamafileProcess.Start();
                Debug.Log("[LlamafileClient] Server started, waiting for initialization...");
                
                // Wait for server to be ready
                await Task.Delay(5000); // Adjust based on model load time
                
                Debug.Log("[LlamafileClient] Server ready!");
            }
            catch (Exception e)
            {
                Debug.LogError($"[LlamafileClient] Failed to start server: {e.Message}");
            }
        }
        
        /// <summary>
        /// Send a chat completion request.
        /// </summary>
        public async Task<string> ChatCompletion(List<ChatMessage> messages, float temperature = 0.7f, int maxTokens = 500)
        {
            var requestBody = new
            {
                model = model,
                messages = messages,
                temperature = temperature,
                max_tokens = maxTokens
            };
            
            string jsonBody = JsonUtility.ToJson(requestBody);
            
            using (var request = new UnityWebRequest($"{baseUrl}/chat/completions", "POST"))
            {
                byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonBody);
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                request.SetRequestHeader("Authorization", $"Bearer {apiKey}");
                
                var operation = request.SendWebRequest();
                
                while (!operation.isDone)
                    await Task.Yield();
                
                if (request.result == UnityWebRequest.Result.Success)
                {
                    var response = JsonUtility.FromJson<ChatCompletionResponse>(request.downloadHandler.text);
                    return response?.choices?[0]?.message?.content ?? "";
                }
                else
                {
                    Debug.LogError($"[LlamafileClient] Request failed: {request.error}");
                    return null;
                }
            }
        }
        
        /// <summary>
        /// Stop the llamafile server.
        /// </summary>
        public void StopServer()
        {
            if (llamafileProcess != null && !llamafileProcess.HasExited)
            {
                llamafileProcess.Kill();
                llamafileProcess = null;
                Debug.Log("[LlamafileClient] Server stopped");
            }
        }
        
        private void OnDestroy()
        {
            StopServer();
        }
    }
    
    [System.Serializable]
    public class ChatMessage
    {
        public string role;
        public string content;
    }
    
    [System.Serializable]
    public class ChatCompletionResponse
    {
        public Choice[] choices;
    }
    
    [System.Serializable]
    public class Choice
    {
        public Message message;
    }
    
    [System.Serializable]
    public class Message
    {
        public string content;
    }
}
```

### Phase 3: Integration with NAAD Dialogue System

Replace Supabase/Gemini calls with local Llamafile:

```csharp
// In NAAD dialogue service
public class LocalDialogueService : IDialogueService
{
    private LlamafileClient llamafileClient;
    
    public async Task<string> GetNPCResponse(string npcName, string playerInput, string context)
    {
        var messages = new List<ChatMessage>
        {
            new ChatMessage { role = "system", content = $"You are {npcName}, a character in a Nigerian nightlife game. {context}" },
            new ChatMessage { role = "user", content = playerInput }
        };
        
        return await llamafileClient.ChatCompletion(messages);
    }
}
```

## Advantages Over LLMUnity

| Feature | LLMUnity | Llamafile |
|---------|----------|-----------|
| **Integration** | Unity plugin (complex) | HTTP API (simple) |
| **Size** | 3.9 GB native libs | 1.6 GB single file |
| **Platforms** | Limited | Universal (any OS) |
| **Updates** | Package updates | Download new file |
| **Flexibility** | Locked to llama.cpp | Any OpenAI-compatible API |
| **Maintenance** | Unity-specific | Standalone executable |

## Trust Boundaries

### Current Architecture (Supabase + Gemini)
```
Unity (untrusted) → Supabase Edge Function → Gemini API → Response
```

### New Architecture (Local Llamafile)
```
Unity (untrusted) → Llamafile (localhost) → Local LLM → Response
```

**Benefits**:
- No data leaves the device
- No API keys needed
- Works offline
- Lower latency
- No cloud costs

**Considerations**:
- Model runs on user's device (CPU/GPU intensive)
- Need to manage process lifecycle
- Model file must be distributed with game

## Deployment Strategy

### Option 1: Bundle with Game
- Include llamafile in build
- Pros: Works offline, no downloads
- Cons: Large download size

### Option 2: Download on First Run
- Download llamafile on first launch
- Pros: Smaller initial download
- Cons: Requires internet for first run

### Option 3: Hybrid
- Bundle small model (0.8B)
- Offer download for larger models
- Pros: Best of both worlds
- Cons: More complex implementation

## Performance Considerations

### Mobile Devices
- Qwen3.5-0.8B may be too slow on low-end devices
- Consider cloud fallback for mobile
- Test on target devices before release

### Desktop Devices
- Should run well on modern CPUs
- GPU acceleration possible with CUDA/Vulkan builds
- Can use larger models (2B, 4B, 9B)

## Security

- Llamafile runs locally (no network exposure by default)
- Use `--nobrowser` flag to prevent web UI
- API key optional for local use
- No sensitive data sent to external servers

## Troubleshooting

### Server won't start
- Check if port 8080 is available
- Verify llamafile has execute permissions (Linux/macOS)
- Check Windows: rename to .exe

### Slow responses
- Use smaller model (0.8B vs 2B)
- Reduce max_tokens
- Check CPU/GPU usage
- Consider quantization (Q4 vs Q8)

### Model not loading
- Verify file integrity (SHA256)
- Check available RAM/VRAM
- Try different quantization

## References

- Mozilla.ai Llamafile Docs: https://docs.mozilla.ai/llamafile/
- Hugging Face Models: https://huggingface.co/mozilla-ai/llamafile_0.10
- Qwen3.5 Model: https://huggingface.co/Qwen/Qwen3.5-0.8B/
- OpenAI API Compatibility: https://platform.openai.com/docs/api-reference

---

*Documented: 2025-11-28*
*Project: NAIJA AFTER DARK*
*Status: Ready for implementation*

## Asset Cleanup Status

### Completed
- ✅ Removed LLMUnity package (15 MB)
- ✅ Removed StreamingAssets/LlamaLib (3.9 GB)
- ✅ Total space saved: ~3.9 GB

### Current Project Size
- **Assets**: 1.3 GB (down from 5.2 GB)
- **NAAD-specific**: 129 MB
- **Third-party assets**: ~1.17 GB

### Third-Party Assets Status

| Asset Pack | Size | Used by NAAD? | Status |
|------------|------|---------------|--------|
| Versatile Studio Assets | 411 MB | ✅ Yes (scene pipeline) | KEEP |
| Brick Project Studio | 351 MB | ✅ Yes (scene pipeline) | KEEP |
| PalmTreePack | 264 MB | ❌ No | SAFE TO DELETE |
| Kevin Iglesias | 40 MB | ❌ No | SAFE TO DELETE |
| Marcos Schultz | 11 MB | ❌ No | SAFE TO DELETE |
| Awbmecreations | 1.7 MB | ❌ No | SAFE TO DELETE |
| FreeFlyCamera | 609 KB | ❌ No | SAFE TO DELETE |

### Recommendation

**Keep for now**: Versatile Studio Assets and Brick Project Studio are used by `NaadScenePipeline.cs` for scene generation. If you don't plan to rebuild scenes, these can be removed later.

**Safe to delete**: PalmTreePack, Kevin Iglesias, Marcos Schultz, Awbmecreations, FreeFlyCamera (~316 MB savings)

### Next Steps

1. Download Qwen3.5-0.8B-Q8_0.llamafile (1.6 GB)
2. Implement LlamafileClient.cs in Unity
3. Integrate with NAAD dialogue system
4. Test local LLM inference
5. Optionally remove unused third-party assets
