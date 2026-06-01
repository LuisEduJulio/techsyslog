import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function normalizeWhatsAppDigits(phone: string): string {
  return phone.replace(/\D/g, '');
}

export function isValidWhatsAppPhone(phone: string): boolean {
  let digits = normalizeWhatsAppDigits(phone);

  if (digits.length === 11) digits = `55${digits}`;
  if (digits.length !== 13 || !digits.startsWith('55')) return false;

  const ddd = digits.slice(2, 4);
  const local = digits.slice(4);
  const dddNum = Number.parseInt(ddd, 10);

  return dddNum >= 11 && local.length === 9 && local[0] === '9';
}

export function whatsAppPhoneValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = (control.value as string | null | undefined)?.trim() ?? '';
    if (!value) return { required: true };
    return isValidWhatsAppPhone(value) ? null : { whatsAppPhone: true };
  };
}
