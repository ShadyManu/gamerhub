import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { UserStore } from 'src/app/tabs/user/user.store';

export const authGuard: CanActivateFn = (route, state) => {
  // TODO: Implement authentication logic
  const userStore = inject(UserStore);
  const isLogged = !!userStore.token();
  if (isLogged) {
    return true;
  }

  const router = inject(Router);
  router.navigate(['/user/auth']);
  return false;
};
