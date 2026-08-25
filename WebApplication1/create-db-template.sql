CREATE TABLE CatalogoDB.Products (
    idProducto INT AUTO_INCREMENT PRIMARY KEY,
    internalCode VARCHAR(50) NOT NULL,
    partNumber VARCHAR(50),
    descripcion TEXT
);
