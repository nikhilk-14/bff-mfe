import { HttpClient } from '@angular/common/http';
import { Component } from '@angular/core';

interface Customer {
  id: number;
  name: string;
  address: string;
  city: string;
  email: string;
  phone: string;
  subscriptionStartDate: string; // ISO 8601 date string
  subscriptionEndDate: string; // ISO 8601 date string
}

@Component({
  selector: 'app-customers',
  templateUrl: './customers.component.html',
  styleUrls: ['./customers.component.css']
})
export class CustomersComponent {
  public customers: Customer[] = [];

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.getCustomers();
  }

  getCustomers() {
    this.http.get<Customer[]>('/api/Customer').subscribe(
      (result) => {
        this.customers = result;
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
