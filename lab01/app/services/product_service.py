from app.repositories.product_repository import ProductRepository

class ProductService:
    def __init__(self, repository: ProductRepository):
        self.repository = repository

    def create(self, data: dict):
        if data["price"] <= 0:
            raise ValueError("Цена должна быть больше нуля")
        return self.repository.create(data)
