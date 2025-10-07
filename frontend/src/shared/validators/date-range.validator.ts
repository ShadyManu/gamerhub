import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export const dateRangeValidator: ValidatorFn = (
  control: AbstractControl,
): ValidationErrors | null => {
  const startDateControl = control.parent?.get('startDate');
  if (!startDateControl) {
    return null;
  }

  const startDate = new Date(startDateControl.value);
  const endDate = new Date(control.value);

  if (isNaN(startDate.getTime()) || isNaN(endDate.getTime())) {
    return null;
  }

  return endDate >= startDate ? null : { dateRangeInvalid: true };
};
