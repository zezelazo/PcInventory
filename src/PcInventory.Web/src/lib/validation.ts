import { z } from 'zod';
import { PASSWORD_REQUIREMENTS } from './constants';

// Password validation schema
export const passwordSchema = z
  .string()
  .min(PASSWORD_REQUIREMENTS.MIN_LENGTH, `Password must be at least ${PASSWORD_REQUIREMENTS.MIN_LENGTH} characters`)
  .refine(
    (password) => !PASSWORD_REQUIREMENTS.REQUIRE_UPPERCASE || /[A-Z]/.test(password),
    'Password must contain at least one uppercase letter'
  )
  .refine(
    (password) => !PASSWORD_REQUIREMENTS.REQUIRE_LOWERCASE || /[a-z]/.test(password),
    'Password must contain at least one lowercase letter'
  )
  .refine(
    (password) => !PASSWORD_REQUIREMENTS.REQUIRE_DIGIT || /\d/.test(password),
    'Password must contain at least one digit'
  )
  .refine(
    (password) => !PASSWORD_REQUIREMENTS.REQUIRE_SPECIAL_CHAR || /[!@#$%^&*()_+\-=[\]{};':"\\|,.<>/?]/.test(password),
    'Password must contain at least one special character'
  );

// Email validation schema
export const emailSchema = z
  .string()
  .min(1, 'Email is required')
  .email('Invalid email format');

// Login form schema
export const loginSchema = z.object({
  email: emailSchema,
  password: z.string().min(1, 'Password is required'),
});

// Register form schema
export const registerSchema = z.object({
  email: emailSchema,
  password: passwordSchema,
  confirmPassword: z.string().min(1, 'Please confirm your password'),
  role: z.string().optional(),
}).refine((data) => data.password === data.confirmPassword, {
  message: 'Passwords do not match',
  path: ['confirmPassword'],
});

// Change password form schema
export const changePasswordSchema = z.object({
  currentPassword: z.string().min(1, 'Current password is required'),
  newPassword: passwordSchema,
  confirmPassword: z.string().min(1, 'Please confirm your new password'),
}).refine((data) => data.newPassword === data.confirmPassword, {
  message: 'Passwords do not match',
  path: ['confirmPassword'],
}).refine((data) => data.currentPassword !== data.newPassword, {
  message: 'New password must be different from current password',
  path: ['newPassword'],
});

// Computer form schema
export const computerSchema = z.object({
  ramId: z.string().min(1, 'RAM is required'),
  gpuId: z.string().min(1, 'GPU is required'),
  processorId: z.string().min(1, 'Processor is required'),
  storageId: z.string().min(1, 'Storage is required'),
  psuId: z.string().min(1, 'PSU is required'),
  mainBoardId: z.string().min(1, 'MainBoard is required'),
  weightValue: z.number().min(0, 'Weight must be a positive number'),
  weightUnit: z.string().min(1, 'Weight unit is required'),
});

// Catalog item schemas
export const ramSchema = z.object({
  capacity: z.number().min(1, 'Capacity is required'),
  unit: z.string().min(1, 'Unit is required'),
});

export const gpuSchema = z.object({
  brand: z.string().min(1, 'Brand is required'),
  model: z.string().min(1, 'Model is required'),
});

export const processorSchema = z.object({
  brand: z.string().min(1, 'Brand is required'),
  model: z.string().min(1, 'Model is required'),
});

export const storageSchema = z.object({
  type: z.string().min(1, 'Type is required'),
  capacityValue: z.number().min(1, 'Capacity is required'),
  capacityUnit: z.string().min(1, 'Unit is required'),
});

export const psuSchema = z.object({
  wattage: z.number().min(1, 'Wattage is required'),
});

export const mainBoardSchema = z.object({
  brand: z.string().min(1, 'Brand is required'),
  model: z.string().min(1, 'Model is required'),
});

// Helper function to get all error messages from Zod validation
export function getValidationErrors(error: z.ZodError<unknown>): string[] {
  return error.issues.map((issue) => issue.message);
}

// Helper function to validate and get first error
export function validateField<T>(schema: z.ZodType<T>, value: unknown): { success: boolean; error?: string } {
  const result = schema.safeParse(value);
  if (result.success) {
    return { success: true };
  }
  return { success: false, error: result.error.issues[0]?.message };
}

// Type exports
export type LoginFormData = z.infer<typeof loginSchema>;
export type RegisterFormData = z.infer<typeof registerSchema>;
export type ChangePasswordFormData = z.infer<typeof changePasswordSchema>;
export type ComputerFormData = z.infer<typeof computerSchema>;
