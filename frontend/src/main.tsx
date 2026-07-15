import React, { FormEvent, useEffect, useMemo, useState } from "react";
import { createRoot } from "react-dom/client";
import {
  Banknote,
  BriefcaseBusiness,
  Calculator,
  CheckCircle2,
  LayoutDashboard,
  LogIn,
  LogOut,
  RefreshCw,
  Save,
  ShieldCheck,
  UserPlus,
  Users
} from "lucide-react";
import "./styles.css";
import { ReportsDashboard } from "./components/ReportsDashboard";
import type { AuthUser, EmployeeForm, EmployeeListItem, GosiInput, GosiResult, LoginResponse, PagedResult } from "./types";

type AppView = "dashboard" | "operations";

const defaultEmployeeForm = (): EmployeeForm => {
  const stamp = new Date().toISOString().replace(/\D/g, "").slice(0, 14);

  return {
    employeeNumber: `UI${stamp}`,
    fullNameEnglish: "Interface Test Employee",
    fullNameArabic: "موظف اختبار الواجهة",
    documentNumber: `12${stamp.slice(4, 12)}`,
    workEmail: `ui${stamp}@smit.local`,
    mobileNumber: "966500000003",
    departmentCode: "OPS",
    departmentName: "Operations",
    jobTitle: "Operations Specialist",
    workLocation: "Riyadh",
    bankName: "SNB",
    iban: "SA0380000000608010167519"
  };
};

const currency = new Intl.NumberFormat("en-SA", {
  style: "currency",
  currency: "SAR",
  maximumFractionDigits: 2
});

function App() {
  const [token, setToken] = useState<string>(() => localStorage.getItem("smit.hr.token") ?? "");
  const [user, setUser] = useState<AuthUser | null>(null);
  const [emailOrUsername, setEmailOrUsername] = useState("admin@smit.local");
  const [password, setPassword] = useState("Admin@123456");
  const [message, setMessage] = useState("جاهز للتجربة");
  const [busy, setBusy] = useState(false);
  const [activeView, setActiveView] = useState<AppView>("dashboard");
  const [gosi, setGosi] = useState<GosiInput>({ basicSalary: "12000", housingAllowance: "3000", otherAllowances: "750" });
  const [gosiResult, setGosiResult] = useState<GosiResult | null>(null);
  const [employeeForm, setEmployeeForm] = useState<EmployeeForm>(() => defaultEmployeeForm());
  const [employees, setEmployees] = useState<PagedResult<EmployeeListItem> | null>(null);

  const authHeaders = useMemo(
    () => ({
      Authorization: `Bearer ${token}`
    }),
    [token]
  );

  useEffect(() => {
    if (!token) {
      return;
    }

    void loadCurrentUser(token);
  }, [token]);

  async function api<T>(path: string, init?: RequestInit): Promise<T> {
    const response = await fetch(path, {
      ...init,
      headers: {
        "Content-Type": "application/json",
        ...(init?.headers ?? {})
      }
    });

    if (!response.ok) {
      const problem = await response.text();
      throw new Error(problem || `Request failed with ${response.status}`);
    }

    return (await response.json()) as T;
  }

  async function loadCurrentUser(accessToken = token) {
    try {
      const current = await api<AuthUser>("/api/auth/me", {
        headers: { Authorization: `Bearer ${accessToken}` }
      });
      setUser(current);
      setMessage("تم تحميل بيانات المستخدم");
      await loadEmployees(accessToken);
    } catch {
      localStorage.removeItem("smit.hr.token");
      setToken("");
      setUser(null);
      setMessage("انتهت الجلسة");
    }
  }

  async function login(event: FormEvent) {
    event.preventDefault();
    setBusy(true);
    setMessage("جاري تسجيل الدخول");

    try {
      const result = await api<LoginResponse>("/api/auth/login", {
        method: "POST",
        body: JSON.stringify({ emailOrUsername, password })
      });
      localStorage.setItem("smit.hr.token", result.accessToken);
      setToken(result.accessToken);
      setUser(result.user);
      setMessage("تم تسجيل الدخول");
      await loadEmployees(result.accessToken);
    } catch (error) {
      setMessage(error instanceof Error ? error.message : "تعذر تسجيل الدخول");
    } finally {
      setBusy(false);
    }
  }

  function logout() {
    localStorage.removeItem("smit.hr.token");
    setToken("");
    setUser(null);
    setEmployees(null);
    setActiveView("dashboard");
    setMessage("تم تسجيل الخروج");
  }

  async function calculateGosi(event: FormEvent) {
    event.preventDefault();
    setBusy(true);
    setMessage("جاري حساب GOSI");

    try {
      const result = await api<GosiResult>("/api/payroll/gosi/calculate", {
        method: "POST",
        headers: authHeaders,
        body: JSON.stringify({
          basicSalary: Number(gosi.basicSalary),
          housingAllowance: Number(gosi.housingAllowance),
          otherAllowances: Number(gosi.otherAllowances),
          isSaudiNational: true,
          isGosiEligible: true
        })
      });
      setGosiResult(result);
      setMessage("تم حساب GOSI");
    } catch (error) {
      setMessage(error instanceof Error ? error.message : "تعذر حساب GOSI");
    } finally {
      setBusy(false);
    }
  }

  async function createEmployee(event: FormEvent) {
    event.preventDefault();
    setBusy(true);
    setMessage("جاري إنشاء الموظف");

    try {
      await api<EmployeeListItem>("/api/employees", {
        method: "POST",
        headers: authHeaders,
        body: JSON.stringify({
          ...employeeForm,
          documentType: "NationalId",
          dateOfBirth: "1992-03-03",
          hireDate: "2024-03-01",
          gender: "Male",
          isSaudiNational: true,
          isGosiEligible: true,
          personalEmail: null,
          managerEmployeeId: null
        })
      });
      setEmployeeForm(defaultEmployeeForm());
      setMessage("تم إنشاء الموظف");
      await loadEmployees();
    } catch (error) {
      setMessage(error instanceof Error ? error.message : "تعذر إنشاء الموظف");
    } finally {
      setBusy(false);
    }
  }

  async function loadEmployees(accessToken = token) {
    const result = await api<PagedResult<EmployeeListItem>>("/api/employees?pageNumber=1&pageSize=10", {
      headers: { Authorization: `Bearer ${accessToken}` }
    });
    setEmployees(result);
  }

  if (!token || !user) {
    return (
      <main className="app-shell">
        <section className="mx-auto flex min-h-screen w-full max-w-md items-center px-5">
          <form className="login-card" onSubmit={login}>
            <div className="mb-5 flex items-center gap-3">
              <div className="brand-mark">
                <ShieldCheck size={22} />
              </div>
              <div>
                <h1 className="text-xl font-semibold">SMIT HR</h1>
                <p className="text-sm text-zinc-500">واجهة التشغيل العملية</p>
              </div>
            </div>

            <label className="field">
              <span>المستخدم</span>
              <input value={emailOrUsername} onChange={(event) => setEmailOrUsername(event.target.value)} />
            </label>

            <label className="field">
              <span>كلمة المرور</span>
              <input type="password" value={password} onChange={(event) => setPassword(event.target.value)} />
            </label>

            <button className="primary-button mt-5 w-full" disabled={busy}>
              <LogIn size={18} />
              <span>دخول</span>
            </button>

            <p className="mt-4 min-h-5 text-sm text-zinc-600">{message}</p>
          </form>
        </section>
      </main>
    );
  }

  return (
    <main className="app-shell">
      <header className="app-header">
        <div className="mx-auto flex max-w-7xl items-center justify-between gap-4 px-5 py-4">
          <div className="flex items-center gap-3">
            <div className="brand-mark">
              <ShieldCheck size={22} />
            </div>
            <div>
              <h1 className="text-xl font-semibold">SMIT HR Operations</h1>
              <p className="text-sm text-zinc-500">{user.fullName} · {user.role}</p>
            </div>
          </div>

          <button className="secondary-button" onClick={logout}>
            <LogOut size={18} />
            <span>خروج</span>
          </button>
        </div>
      </header>

      <div className="mx-auto max-w-7xl px-5 pt-4">
        <div className="view-tabs" role="tablist" aria-label="شاشات النظام">
          <button
            className={`view-tab ${activeView === "dashboard" ? "view-tab-active" : ""}`}
            type="button"
            role="tab"
            aria-selected={activeView === "dashboard"}
            onClick={() => setActiveView("dashboard")}
          >
            <LayoutDashboard size={18} />
            <span>الرئيسية</span>
          </button>
          <button
            className={`view-tab ${activeView === "operations" ? "view-tab-active" : ""}`}
            type="button"
            role="tab"
            aria-selected={activeView === "operations"}
            onClick={() => setActiveView("operations")}
          >
            <BriefcaseBusiness size={18} />
            <span>العمليات</span>
          </button>
        </div>
      </div>

      {activeView === "dashboard" ? (
        <ReportsDashboard employees={employees} gosi={gosi} gosiResult={gosiResult} busy={busy} onRefresh={() => void loadEmployees()} />
      ) : (
      <div className="mx-auto grid max-w-7xl gap-4 px-5 py-5 lg:grid-cols-[1fr_1fr]">
        <section className="metric-row lg:col-span-2">
          <Metric icon={<CheckCircle2 size={20} />} label="حالة API" value="متصل" />
          <Metric icon={<Users size={20} />} label="الموظفون" value={String(employees?.totalCount ?? 0)} />
          <Metric icon={<Banknote size={20} />} label="آخر صافي راتب" value={gosiResult ? currency.format(gosiResult.netSalaryBeforeOtherDeductions) : "-"} />
        </section>

        <section className="panel">
          <div className="panel-title">
            <Calculator size={20} />
            <h2>حساب GOSI</h2>
          </div>
          <form className="grid gap-3 md:grid-cols-3" onSubmit={calculateGosi}>
            <NumberField label="الراتب الأساسي" value={gosi.basicSalary} onChange={(value) => setGosi({ ...gosi, basicSalary: value })} />
            <NumberField label="بدل السكن" value={gosi.housingAllowance} onChange={(value) => setGosi({ ...gosi, housingAllowance: value })} />
            <NumberField label="بدلات أخرى" value={gosi.otherAllowances} onChange={(value) => setGosi({ ...gosi, otherAllowances: value })} />
            <button className="primary-button md:col-span-3" disabled={busy}>
              <Calculator size={18} />
              <span>حساب</span>
            </button>
          </form>

          {gosiResult && (
            <div className="mt-4 grid gap-3 sm:grid-cols-2">
              <Result label="الإجمالي" value={currency.format(gosiResult.grossSalary)} />
              <Result label="الأجر الخاضع" value={currency.format(gosiResult.gosiWage)} />
              <Result label="استقطاع الموظف" value={currency.format(gosiResult.totalEmployeeDeduction)} />
              <Result label="مساهمة صاحب العمل" value={currency.format(gosiResult.totalEmployerContribution)} />
            </div>
          )}
        </section>

        <section className="panel">
          <div className="panel-title">
            <UserPlus size={20} />
            <h2>إنشاء موظف</h2>
          </div>
          <form className="grid gap-3 md:grid-cols-2" onSubmit={createEmployee}>
            {Object.entries(employeeForm).map(([key, value]) => (
              <label className="field" key={key}>
                <span>{employeeLabels[key as keyof EmployeeForm]}</span>
                <input value={value} onChange={(event) => setEmployeeForm({ ...employeeForm, [key]: event.target.value })} />
              </label>
            ))}
            <button className="primary-button md:col-span-2" disabled={busy}>
              <Save size={18} />
              <span>حفظ الموظف</span>
            </button>
          </form>
        </section>

        <section className="panel lg:col-span-2">
          <div className="flex items-center justify-between gap-3">
            <div className="panel-title">
              <Users size={20} />
              <h2>قائمة الموظفين</h2>
            </div>
            <button className="secondary-button" onClick={() => void loadEmployees()} disabled={busy}>
              <RefreshCw size={18} />
              <span>تحديث</span>
            </button>
          </div>

          <div className="mt-4 overflow-x-auto">
            <table className="data-table">
              <thead>
                <tr>
                  <th>الرقم</th>
                  <th>الاسم</th>
                  <th>الإدارة</th>
                  <th>المسمى</th>
                  <th>الحالة</th>
                  <th>GOSI</th>
                </tr>
              </thead>
              <tbody>
                {(employees?.items ?? []).map((employee) => (
                  <tr key={employee.id}>
                    <td>{employee.employeeNumber}</td>
                    <td>
                      <div className="font-medium">{employee.fullNameArabic}</div>
                      <div className="text-xs text-zinc-500">{employee.fullNameEnglish}</div>
                    </td>
                    <td>{employee.departmentName}</td>
                    <td>{employee.jobTitle}</td>
                    <td>{employee.status}</td>
                    <td>{employee.isGosiEligible ? "مؤهل" : "غير مؤهل"}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </section>
      </div>
      )}

      <div className="fixed bottom-4 left-4 rounded-md border border-zinc-200 bg-white px-3 py-2 text-sm text-zinc-700 shadow-sm">
        {message}
      </div>
    </main>
  );
}

function Metric({ icon, label, value }: { icon: React.ReactNode; label: string; value: string }) {
  return (
    <div className="metric">
      <div className="brand-icon">{icon}</div>
      <div>
        <div className="text-xs text-zinc-500">{label}</div>
        <div className="text-lg font-semibold">{value}</div>
      </div>
    </div>
  );
}

function NumberField({ label, value, onChange }: { label: string; value: string; onChange: (value: string) => void }) {
  return (
    <label className="field">
      <span>{label}</span>
      <input inputMode="decimal" value={value} onChange={(event) => onChange(event.target.value)} />
    </label>
  );
}

function Result({ label, value }: { label: string; value: string }) {
  return (
    <div className="rounded-md border border-zinc-200 bg-zinc-50 p-3">
      <div className="text-xs text-zinc-500">{label}</div>
      <div className="text-lg font-semibold">{value}</div>
    </div>
  );
}

const employeeLabels: Record<keyof EmployeeForm, string> = {
  employeeNumber: "رقم الموظف",
  fullNameEnglish: "الاسم الإنجليزي",
  fullNameArabic: "الاسم العربي",
  documentNumber: "رقم الهوية",
  workEmail: "بريد العمل",
  mobileNumber: "الجوال",
  departmentCode: "كود الإدارة",
  departmentName: "الإدارة",
  jobTitle: "المسمى الوظيفي",
  workLocation: "موقع العمل",
  bankName: "البنك",
  iban: "IBAN"
};

createRoot(document.getElementById("root")!).render(<App />);
