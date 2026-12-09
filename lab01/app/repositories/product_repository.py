from sqlalchemy.orm import Session
from app.models import Product

class ProductRepository:
    def __init__(self, db: Session):
        self.db = db

    def list_active(self):
        return self.db.query(Product).filter(Product.is_active.is_(True)).all()

    def get(self, product_id: int):
        return self.db.get(Product, product_id)

    def create(self, data: dict):
        product = Product(**data)
        self.db.add(product)
        self.db.commit()
        self.db.refresh(product)
        return product
