import React from "react";
import {
  Banknote,
  BarChart3,
  Building2,
  CheckCircle2,
  CircleDollarSign,
  RefreshCw,
  TrendingUp,
  Users
} from "lucide-react";
import type { EmployeeListItem, GosiInput, GosiResult, PagedResult } from "../types";

type ReportsDashboardProps = {
  employees: PagedResult<EmployeeListItem> | null;
  gosi: GosiInput;
  gosiResult: GosiResult | null;
  busy: boolean;
  onRefresh: () => void;
};

type BreakdownItem = {
  label: string;
  value: number;
  percent: number;
};

const currency = new Intl.NumberFormat("en-SA", {
  style: "currency",
  currency: "SAR",
  maximumFractionDigits: 0
});

export function ReportsDashboard({ employees, gosi, gosiResult, busy, onRefresh }: ReportsDashboardProps) {
  const employeeItems = employees?.items ?? [];
  const totalEmployees = employees?.totalCount ?? employeeItems.length;
  const sampledEmployees = employeeItems.length;
  const activeEmployees = employeeItems.filter((employee) => employee.status.toLowerCase() === "active" || employee.status === "نشط").length;
  const saudiEmployees = employeeItems.filter((employee) => employee.isSaudiNational).length;
  const gosiEligibleEmployees = employeeItems.filter((employee) => employee.isGosiEligible).length;
  const departmentCount = new Set(employeeItems.map((employee) => employee.departmentName || "غير محدد")).size;
  const departmentBreakdown = buildBreakdown(employeeItems, (employee) => employee.departmentName || "غير محدد");
  const statusBreakdown = buildBreakdown(employeeItems, (employee) => translateStatus(employee.status));
  const gosiPercent = percentage(gosiEligibleEmployees, sampledEmployees);
  const activePercent = percentage(activeEmployees, sampledEmployees);
  const saudiPercent = percentage(saudiEmployees, sampledEmployees);
  const payrollBreakdown = buildPayrollBreakdown(gosi, gosiResult);
  const monthlyPayrollEstimate = payrollBreakdown.total * totalEmployees;

  return (
    <div className="dashboard-shell">
      <section className="dashboard-hero">
        <div className="dashboard-title">
          <p>لوحة التقارير</p>
          <h2>الرئيسية</h2>
        </div>

        <button className="secondary-button" onClick={onRefresh} disabled={busy}>
          <RefreshCw size={18} />
          <span>تحديث التقارير</span>
        </button>
      </section>

      <section className="report-metrics">
        <ReportMetric icon={<Users size={22} />} label="إجمالي الموظفين" value={String(totalEmployees)} detail={`${sampledEmployees} في الصفحة الحالية`} />
        <ReportMetric icon={<CheckCircle2 size={22} />} label="جاهزية GOSI" value={`${gosiPercent}%`} detail={`${gosiEligibleEmployees} مؤهل`} />
        <ReportMetric icon={<Building2 size={22} />} label="الإدارات" value={String(departmentCount)} detail="حسب البيانات المعروضة" />
        <ReportMetric icon={<Banknote size={22} />} label="تقدير كتلة الرواتب" value={currency.format(monthlyPayrollEstimate)} detail="حسب مدخلات GOSI الحالية" />
      </section>

      <section className="dashboard-grid">
        <div className="chart-panel">
          <ChartHeader icon={<BarChart3 size={20} />} title="توزيع الموظفين حسب الإدارة" />
          <HorizontalBarChart items={departmentBreakdown} emptyText="لا توجد بيانات موظفين لعرضها" />
        </div>

        <div className="chart-panel">
          <ChartHeader icon={<TrendingUp size={20} />} title="مؤشرات الامتثال" />
          <div className="donut-layout">
            <DonutChart value={gosiPercent} label="GOSI" />
            <div className="legend-list">
              <LegendItem label="الموظفون النشطون" value={`${activePercent}%`} />
              <LegendItem label="السعوديون" value={`${saudiPercent}%`} />
              <LegendItem label="مؤهلو GOSI" value={`${gosiPercent}%`} />
            </div>
          </div>
        </div>

        <div className="chart-panel">
          <ChartHeader icon={<CircleDollarSign size={20} />} title="تحليل الأجر والتأمينات" />
          <PayrollBars items={payrollBreakdown.items} />
        </div>

        <div className="chart-panel">
          <ChartHeader icon={<Users size={20} />} title="حالة القوى العاملة" />
          <StatusBreakdown items={statusBreakdown} total={sampledEmployees} />
        </div>
      </section>
    </div>
  );
}

function ReportMetric({ icon, label, value, detail }: { icon: React.ReactNode; label: string; value: string; detail: string }) {
  return (
    <div className="report-metric">
      <div className="report-metric-icon">{icon}</div>
      <div>
        <div className="report-metric-label">{label}</div>
        <div className="report-metric-value">{value}</div>
        <div className="report-metric-detail">{detail}</div>
      </div>
    </div>
  );
}

function ChartHeader({ icon, title }: { icon: React.ReactNode; title: string }) {
  return (
    <div className="chart-header">
      <div className="brand-icon">{icon}</div>
      <h3>{title}</h3>
    </div>
  );
}

function HorizontalBarChart({ items, emptyText }: { items: BreakdownItem[]; emptyText: string }) {
  if (items.length === 0) {
    return <div className="empty-report">{emptyText}</div>;
  }

  return (
    <div className="bar-chart">
      {items.map((item) => (
        <div className="bar-row" key={item.label}>
          <div className="bar-label">
            <span>{item.label}</span>
            <strong>{item.value}</strong>
          </div>
          <div className="bar-track">
            <div className="bar-fill" style={{ width: `${item.percent}%` }} />
          </div>
        </div>
      ))}
    </div>
  );
}

function DonutChart({ value, label }: { value: number; label: string }) {
  const style = { "--value": `${clamp(value)}%` } as React.CSSProperties & { "--value": string };

  return (
    <div className="donut-chart" style={style}>
      <span>{value}%</span>
      <small>{label}</small>
    </div>
  );
}

function LegendItem({ label, value }: { label: string; value: string }) {
  return (
    <div className="legend-item">
      <span>{label}</span>
      <strong>{value}</strong>
    </div>
  );
}

function PayrollBars({ items }: { items: BreakdownItem[] }) {
  const maxValue = Math.max(1, ...items.map((item) => item.value));

  return (
    <div className="payroll-bars">
      {items.map((item) => (
        <div className="payroll-row" key={item.label}>
          <div className="payroll-label">
            <span>{item.label}</span>
            <strong>{currency.format(item.value)}</strong>
          </div>
          <div className="bar-track">
            <div className="payroll-fill" style={{ width: `${Math.round((item.value / maxValue) * 100)}%` }} />
          </div>
        </div>
      ))}
    </div>
  );
}

function StatusBreakdown({ items, total }: { items: BreakdownItem[]; total: number }) {
  if (items.length === 0) {
    return <div className="empty-report">لا توجد حالات موظفين لعرضها</div>;
  }

  return (
    <div className="status-list">
      {items.map((item) => (
        <div className="status-item" key={item.label}>
          <div>
            <span>{item.label}</span>
            <strong>{item.value}</strong>
          </div>
          <small>{percentage(item.value, total)}%</small>
        </div>
      ))}
    </div>
  );
}

function buildBreakdown(items: EmployeeListItem[], selector: (item: EmployeeListItem) => string): BreakdownItem[] {
  const counts = new Map<string, number>();

  for (const item of items) {
    const label = selector(item);
    counts.set(label, (counts.get(label) ?? 0) + 1);
  }

  return [...counts.entries()]
    .sort((first, second) => second[1] - first[1])
    .slice(0, 5)
    .map(([label, value]) => ({
      label,
      value,
      percent: percentage(value, items.length)
    }));
}

function buildPayrollBreakdown(gosi: GosiInput, gosiResult: GosiResult | null): { total: number; items: BreakdownItem[] } {
  if (gosiResult) {
    return {
      total: gosiResult.grossSalary,
      items: [
        { label: "الإجمالي", value: gosiResult.grossSalary, percent: 100 },
        { label: "الأجر الخاضع", value: gosiResult.gosiWage, percent: percentage(gosiResult.gosiWage, gosiResult.grossSalary) },
        { label: "استقطاع الموظف", value: gosiResult.totalEmployeeDeduction, percent: percentage(gosiResult.totalEmployeeDeduction, gosiResult.grossSalary) },
        { label: "مساهمة صاحب العمل", value: gosiResult.totalEmployerContribution, percent: percentage(gosiResult.totalEmployerContribution, gosiResult.grossSalary) }
      ]
    };
  }

  const basicSalary = parseAmount(gosi.basicSalary);
  const housingAllowance = parseAmount(gosi.housingAllowance);
  const otherAllowances = parseAmount(gosi.otherAllowances);
  const total = basicSalary + housingAllowance + otherAllowances;

  return {
    total,
    items: [
      { label: "الراتب الأساسي", value: basicSalary, percent: percentage(basicSalary, total) },
      { label: "بدل السكن", value: housingAllowance, percent: percentage(housingAllowance, total) },
      { label: "بدلات أخرى", value: otherAllowances, percent: percentage(otherAllowances, total) }
    ]
  };
}

function parseAmount(value: string): number {
  const parsed = Number(value);
  return Number.isFinite(parsed) ? parsed : 0;
}

function translateStatus(status: string): string {
  if (status.toLowerCase() === "active") {
    return "نشط";
  }

  if (status.toLowerCase() === "inactive") {
    return "غير نشط";
  }

  return status || "غير محدد";
}

function percentage(value: number, total: number): number {
  if (total <= 0) {
    return 0;
  }

  return clamp(Math.round((value / total) * 100));
}

function clamp(value: number): number {
  return Math.min(100, Math.max(0, value));
}
