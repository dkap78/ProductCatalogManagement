import { bootstrapApplication } from '@angular/platform-browser';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptors }
  from '@angular/common/http';
import { provideAnimations }
  from '@angular/platform-browser/animations';

import { App } from './app/app';
import { appRoutes } from './app/app.routes';

import { authInterceptor }
  from './app/core/interceptors/auth.interceptor';

bootstrapApplication(App, {

  providers: [

    provideRouter(appRoutes),

    provideHttpClient(
      withInterceptors([authInterceptor])
    ),

    provideAnimations()

  ]

}).catch(err => console.error(err));