import { Component, Injector } from '@angular/core';
import { AuthService, Session } from '../auth.service';
import { Observable } from 'rxjs';

export let AppInjector: Injector;

@Component({
  selector: 'app-user-session',
  templateUrl: './user-session.component.html',
  styleUrls: ['./user-session.component.css']
})
export class UserSessionComponent {
  public session$: Observable<Session>;

  constructor(private auth: AuthService) {
    this.session$ = auth.getSession();
  }

  ngOnInit(): void {
  }
}
