import { HttpClient } from '@angular/common/http';
import { Component } from '@angular/core';

interface Employee {
  id: number;
  name: string;
  email: string;
  phone: string;
  dateOfBirth: string; // ISO 8601 date string
  location: string;
}

@Component({
  selector: 'app-employees',
  templateUrl: './employees.component.html',
  styleUrls: ['./employees.component.css']
})
export class EmployeesComponent {
  public employees: Employee[] = [];

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.getEmployees();
  }

  getEmployees() {
    this.http.get<Employee[]>('/api/Employee').subscribe(
      (result) => {
        this.employees = result;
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
