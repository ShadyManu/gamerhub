import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export const confirmPasswordValidator: ValidatorFn = (
  control: AbstractControl,
): ValidationErrors | null => {
  if (!control.parent) {
    return null;
  }

  const newPassword = control.parent.get('newPassword')?.value;
  const confirmPassword = control.value;

  return newPassword === confirmPassword ? null : { passwordMismatch: true };
};
