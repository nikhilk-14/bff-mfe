import { HTTP_INTERCEPTORS, HttpClientModule } from '@angular/common/http';
import { DoBootstrap, Injector, NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { createCustomElement } from '@angular/elements';

import { AppComponent } from './app.component';
import { ProductsComponent } from './product/products/products.component';
import { RouterModule } from '@angular/router';
import { CsrfHeaderInterceptor } from './csrf-header.interceptor';
import { AuthService } from './auth.service';
import { Subscription } from 'rxjs';

export let AppInjector: Injector;

@NgModule({
  declarations: [
    AppComponent,
    ProductsComponent
  ],
  imports: [
    BrowserModule, HttpClientModule,
    RouterModule.forRoot([
      { 
        path: '',
        pathMatch: 'full',
        redirectTo: 'products'
      },
      {
        path: 'products',
        loadChildren: () => import('./product/product.module').then(m => m.ProductModule)
      }
    ])
  ],
  providers: [
    {
      provide: HTTP_INTERCEPTORS,
      useClass: CsrfHeaderInterceptor,
      multi: true,
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule implements DoBootstrap { 
  //private anonSubscription: Subscription;
  public anonymous$ = this.auth.getIsAnonymous();

  constructor(private injector: Injector, private auth: AuthService) {
    AppInjector = injector;
  }

  ngDoBootstrap() {
    this.anonymous$.subscribe(value => {
      if (value) {
        window.location.href = '/bff/login';
      } else {
        const ce = createCustomElement(AppComponent, { injector: this.injector });
        customElements.define('app-root', ce);
      }
    });
  }
}
