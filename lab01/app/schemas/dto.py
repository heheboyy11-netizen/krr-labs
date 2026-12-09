from pydantic import BaseModel, ConfigDict, Field

class UserCreate(BaseModel):
    name: str = Field(min_length=2, max_length=120)
    email: str
    password_hash: str = Field(min_length=8)

class UserOut(BaseModel):
    model_config = ConfigDict(from_attributes=True)
    id: int
    name: str
    email: str

class ProductCreate(BaseModel):
    category_id: int
    name: str
    description: str = ""
    price: float = Field(gt=0)

class ProductOut(BaseModel):
    model_config = ConfigDict(from_attributes=True)
    id: int
    category_id: int
    name: str
    description: str
    price: float
    is_active: bool

class CartItemCreate(BaseModel):
    product_id: int
    quantity: int = Field(gt=0, le=100)
