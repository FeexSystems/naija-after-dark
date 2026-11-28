# LLMUnity / LlamaLib Integration Documentation

## Overview

NAAD previously integrated **LLMUnity** (UndreamAI) for local LLM inference using **LlamaLib** native libraries. This documentation captures the intelligence and configuration before removing the StreamingAssets folder.

## Architecture

### Components
- **LLMUnity Package**: Unity C# wrapper for LLM inference
- **LlamaLib**: Native C++ library (llama.cpp based) for actual LLM execution
- **StreamingAssets/LlamaLib-v2.0.5**: Platform-specific native binaries (3.9 GB)

### Supported Platforms (Native Libraries)
- Android ARM64
- Android x64
- iOS ARM64
- Linux x64 (AVX, AVX2, AVX512, CUDA, Vulkan variants)
- macOS ARM64, Universal, x64
- Windows x64
- visionOS ARM64

## Key Features

### LLM Server (LLM.cs)
- Local LLM inference without internet
- Remote server mode (port 13333 default)
- API key authentication support
- SSL certificate support
- Multi-threading support
- GPU acceleration (NVIDIA, AMD, Apple Metal)
- LORA adapter support
- Flash attention optimization
- Reasoning/thinking mode
- Embedding model support

### Configuration Options
```csharp
// LLM Inspector Fields
_remote = false;              // Enable remote server
_port = 13333;               // Server port
_APIKey = "";                // API key for auth
_numThreads = -1;            // Thread count (-1 = all)
_numGPULayers = 0;           // GPU layers (0 = CPU only)
_parallelPrompts = 1;        // Parallel prompt processing
_contextSize = 8192;         // Context window size
_batchSize = 512;            // Batch size
_model = "";                 // GGUF model path
_flashAttention = false;     // Flash attention
_reasoning = false;          // Thinking mode
_lora = "";                  // LORA adapters
_loraWeights = "";           // LORA weights
```

### LLMClient (LLMClient.cs)
- High-level API for LLM interactions
- Chat completion
- Text completion
- Embedding generation
- Streaming responses

### LLMCharacter (LLMCharacter.cs)
- AI character behavior
- Personality system
- Memory/RAG integration
- Response generation

### RAG System (RAG/)
- Retrieval-Augmented Generation
- Semantic search (ANN)
- Vector embeddings
- Document chunking
- Knowledge base integration

## Model Requirements

### Supported Formats
- GGUF (llama.cpp format)
- Quantized models (Q4, Q5, Q8, etc.)
- LORA adapters

### Model Recommendations
- Small models (7B parameters) for mobile
- Medium models (13B-30B) for desktop
- Large models (70B+) for server

## Integration Points

### With NAAD Architecture
- **Current**: Supabase + Gemini (cloud-based)
- **Previous**: LLMUnity + LlamaLib (local inference)
- **Future**: TBD (user mentioned "better AI LLM alternative")

### Trust Boundaries
- LLMUnity runs locally (client-side)
- No data leaves the device
- Can be replaced with cloud API if needed

## Removal Notes

### What Was Removed
- `Assets/StreamingAssets/LlamaLib-v2.0.5/` (3.9 GB)
- Platform-specific native libraries
- LlamaLib C++ binaries

### What Remains
- `Assets/LLMUnity/` (C# scripts, ~47 files)
- Documentation and examples
- Editor scripts
- Runtime scripts

### Breaking Changes
- LLMUnity will not function without native libraries
- Any code referencing LLMUnity/LLM classes will fail
- Need to remove or replace LLMUnity dependencies

## Migration Path

If replacing with a different LLM solution:

1. **Identify LLMUnity usage**:
   ```bash
   grep -r "LLMUnity\|LLMClient\|LLMCharacter" Assets/NAAD/
   ```

2. **Remove LLMUnity package**:
   - Delete `Assets/LLMUnity/` folder
   - Remove from Package Manager if installed

3. **Implement new LLM integration**:
   - Cloud API (OpenAI, Anthropic, etc.)
   - Different local LLM (Ollama, LM Studio, etc.)
   - Custom solution

4. **Update NAAD dialogue system**:
   - Replace LLMUnity calls with new API
   - Maintain server-authoritative architecture
   - Update trust boundaries as needed

## References

- LLMUnity GitHub: https://github.com/undreamai/LLMUnity
- LlamaLib GitHub: https://github.com/undreamai/LlamaLib
- llama.cpp: https://github.com/ggerganov/llama.cpp
- Asset Store: https://assetstore.unity.com/packages/slug/273604

## License

- LLMUnity: Apache 2.0
- LlamaLib: Apache 2.0
- llama.cpp: MIT

---

*Documented: 2025-11-28*
*Project: NAIJA AFTER DARK*
