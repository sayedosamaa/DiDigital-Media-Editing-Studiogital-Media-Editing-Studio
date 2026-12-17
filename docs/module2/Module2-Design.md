
# Module 2 - Design Patterns

## 1. Factory Method

### Intent
Define a common interface for creating assets while allowing subclasses to decide which concrete asset type to instantiate.

### Implementation

- Creator: AssetImporter
- Factory Method: CreateAsset()
- Concrete Creators:
  - ImageImporter
  - AudioImporter
  - VideoImporter
  - TextImporter
- Products:
  - ImageAsset
  - AudioAsset
  - VideoAsset
  - TextAsset

### How it works

Each importer shares the same import workflow, but overrides CreateAsset() to create its corresponding asset type.

This avoids placing all asset creation logic inside one large conditional statement.

---

## 2. Abstract Factory

### Intent
Provide an interface for creating families of related products without specifying their concrete classes.

### Implementation

- Abstract Factory: IMediaFactory
- Concrete Factories:
  - ImageMediaFactory
  - AudioMediaFactory
  - VideoMediaFactory
  - TextMediaFactory

Each concrete factory creates a compatible family of products:

1. IImporter
2. IAssetValidator
3. IMetadataReader

### How it works

ImporterFactory selects the appropriate media factory based on the file extension.

The selected factory creates the matching importer, validator, and metadata reader.

For example, ImageMediaFactory creates an ImageImporter, ImageValidator, and ImageMetadataReader.

This keeps products from different media families from being mixed accidentally.

---

## 3. Adapter

### Intent
Allow different metadata-reading APIs to work through one common interface.

### Implementation

- Target Interface: IMetadataReader
- Client: AssetImporter
- Concrete Adapters:
  - ImageMetadataReader
  - AudioMetadataReader
  - VideoMetadataReader
  - TextMetadataReader

### Adaptees (existing APIs)

- ImageMetadataReader adapts System.Drawing.Image.
- AudioMetadataReader adapts TagLib.File audio metadata APIs.
- VideoMetadataReader adapts TagLib.File video metadata APIs.
- TextMetadataReader adapts System.IO file-reading APIs.

### How it works

AssetImporter does not need to know which external library reads the metadata.

It only depends on IMetadataReader.Read().

Each concrete adapter translates its underlying API's result into a common dictionary of metadata values.

This makes the importing workflow independent of the specific metadata-reading library.

---

## Validation Responsibility

Every AssetImporter receives an IAssetValidator.

Before reading metadata or creating an asset, Import() calls Validate().

If validation fails, AssetValidationException is thrown with the validation errors.

This ensures that direct importer calls cannot bypass validation.
