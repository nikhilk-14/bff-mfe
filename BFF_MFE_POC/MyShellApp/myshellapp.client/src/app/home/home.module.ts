import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { HomeRoutingModule } from './home-routing.module';
import { WeatherForecastComponent } from '../weather-forecast/weather-forecast.component';
import { UserSessionComponent } from '../user-session/user-session.component';
import { RouterModule } from '@angular/router';


@NgModule({
  declarations: [
    WeatherForecastComponent,
    UserSessionComponent
  ],
  imports: [
    CommonModule,
    HomeRoutingModule,
    RouterModule.forChild([
      { 
        path: '',
        pathMatch: 'full',
        redirectTo: 'weather-forecast'
      },
      { 
        path: 'weather-forecast',
        component: WeatherForecastComponent
      },
      { 
        path: 'user-session',
        component: UserSessionComponent
      }
    ])
  ]
})
export class HomeModule { }
