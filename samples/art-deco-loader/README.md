# Ingestor

'Inspired' by [Guy Rose](https://github.com/guyroyse/)s NDC talk: [Modern Problems Require Modern Solutions - NDC Oslo 2025](https://www.youtube.com/watch?v=x1l5LgAeGOw), implemented by Copilot. Since I didnt know how to do it in C# :blush:

See [modern-problems-require-modern-solutions](https://github.com/guyroyse/modern-problems-require-modern-solutions/blob/main/code/meme-loader/src/embedder.ts) for more information.

This assumes you are running `qdrant` locally:
```powershell
docker run -p 6333:6333 -p 6334:6334 -v "${PWD}\qdrant_storage:/qdrant/storage" qdrant/qdrant
```