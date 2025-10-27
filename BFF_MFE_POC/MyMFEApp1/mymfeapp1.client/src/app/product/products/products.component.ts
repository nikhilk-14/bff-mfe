import { HttpClient } from '@angular/common/http';
import { Component } from '@angular/core';

interface Product {
  id: number;
  name: string;
  description: string;
  category: string;
  quantity: number;
  price: number;
  expiryDate: string; // ISO 8601 date string
}

@Component({
  selector: 'app-products',
  templateUrl: './products.component.html',
  styleUrls: ['./products.component.css']
})
export class ProductsComponent {
  public products: Product[] = [];

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.getProducts();
  }

  getProducts() {
    this.http.get<Product[]>('/api/Product').subscribe(
      (result) => {
        this.products = result;
      },
      (error) => {
        console.error(error);
        if (error.status === 401) {
          console.error('You are not authorized to access this resource, redirecting to login page');
          window.location.href = '/bff/login';
        }
      }
    );
  }
}
