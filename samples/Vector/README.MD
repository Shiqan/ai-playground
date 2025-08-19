
# Qdrant Vector Database

See [Qdrant Documentation](https://qdrant.tech/documentation/quickstart/) for more details.

```powershell
docker run -p 6333:6333 -p 6334:6334 `
    -v "${PWD}\qdrant_storage:/qdrant/storage" `
    qdrant/qdrant
```