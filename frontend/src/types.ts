export type AuthUser = {
  id: string;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  role: string;
  employeeId: string | null;
  isActive: boolean;
  lastLoginAtUtc: string | null;
};

export type LoginResponse = {
  accessToken: string;
  expiresAtUtc: string;
  user: AuthUser;
};

export type GosiInput = {
  basicSalary: string;
  housingAllowance: string;
  otherAllowances: string;
};

export type GosiResult = {
  grossSalary: number;
  gosiWage: number;
  totalEmployeeDeduction: number;
  totalEmployerContribution: number;
  netSalaryBeforeOtherDeductions: number;
};

export type EmployeeListItem = {
  id: string;
  employeeNumber: string;
  fullNameEnglish: string;
  fullNameArabic: string;
  departmentName: string;
  jobTitle: string;
  status: string;
  isSaudiNational: boolean;
  isGosiEligible: boolean;
};

export type PagedResult<T> = {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
};

export type EmployeeForm = {
  employeeNumber: string;
  fullNameEnglish: string;
  fullNameArabic: string;
  documentNumber: string;
  workEmail: string;
  mobileNumber: string;
  departmentCode: string;
  departmentName: string;
  jobTitle: string;
  workLocation: string;
  bankName: string;
  iban: string;
};
