import base64
import numpy as np
import pandas as pd
import requests
import torch

from transformers import CLIPProcessor, CLIPModel
from PIL import Image
from qdrant_client import QdrantClient
from qdrant_client.http import models as qdrant_models

# Load the processor and model
processor = CLIPProcessor.from_pretrained("openai/clip-vit-base-patch32")
model = CLIPModel.from_pretrained("openai/clip-vit-base-patch32")

# Connect to local Qdrant instance
qdrant = QdrantClient(host="localhost", port=6333)

COLLECTION_NAME = "artwork-embeddings"
VECTOR_SIZE = 512

# Create collection if it doesn't exist
if COLLECTION_NAME not in [c.name for c in qdrant.get_collections().collections]:
    qdrant.recreate_collection(
        collection_name=COLLECTION_NAME,
        vectors_config=qdrant_models.VectorParams(size=VECTOR_SIZE, distance=qdrant_models.Distance.COSINE),
    )

# Load the data
data = pd.read_csv('H:\\Projects\\AIPlayground\\samples\\art-deco-loader\\artwork-data.csv')

# loop through the rows
for index, row in data.iterrows():
    # Extract the values from the row
    title = row['title']
    author = row['author']
    image_url = row['image_url']

    # Preprocess image
    try:
      image = Image.open(requests.get(image_url, stream=True).raw)
      inputs = processor(images=image, return_tensors="pt")
    except Exception as e:
      print(f"Error processing image {image_url}: {e}")
      continue

    # Extract image embedding (batch_size x 512)
    with torch.no_grad():
        image_features = model.get_image_features(**inputs)

    # Convert to numpy array and normalize
    embedding = image_features[0].numpy()
    embedding /= np.linalg.norm(embedding)

    # Convert to base64
    embedding_bytes = embedding.astype(np.float32).tobytes()
    embedding_b64 = base64.b64encode(embedding_bytes).decode('utf-8')

    # Store in Qdrant
    qdrant.upsert(
        collection_name=COLLECTION_NAME,
        points=[
            qdrant_models.PointStruct(
                id=index,
                vector=embedding.tolist(),
                payload={
                    "title": title,
                    "author": author,
                    "image_url": image_url,
                },
            )
        ],
    )

    print(f"Stored embedding for '{title}' in Qdrant.")