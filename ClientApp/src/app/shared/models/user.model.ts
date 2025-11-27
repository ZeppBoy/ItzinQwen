export interface User {
  userId: string;
  email: string;
  firstName: string;
  lastName: string;
  preferredLanguage: string;
  createdDate: Date;
  lastLoginDate: Date | null;
  isEmailVerified: boolean;
}