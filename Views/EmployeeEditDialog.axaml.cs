using Avalonia.Controls;
using proekt.Models;
using System;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Input;

namespace proekt.Views
{
    public partial class EmployeeEditDialog : Window
    {
        private Employee _model;

        public EmployeeEditDialog()
        {
            InitializeComponent();
            _model = new Employee
            {
                HireDate = DateOnly.FromDateTime(DateTime.Today),
                BirthDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-20))
            };
            FillInputsFromModel();
            AttachLiveValidation();
        }

        public EmployeeEditDialog(Employee existing) : this()
        {
            _model = existing;
            FillInputsFromModel();
        }

        private void ShowError(string message)
        {
            Title = $"Ошибка: {message}";
        }

        private bool ValidateFullName(string? fullName, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(fullName))
            {
                error = "ФИО обязательно";
                return false;
            }

            if (fullName.Any(char.IsDigit))
            {
                error = "В ФИО нельзя использовать цифры";
                return false;
            }

            if (!fullName.All(c => char.IsLetter(c) || c == ' ' || c == '-' || c == '\''))
            {
                error = "ФИО должно содержать только буквы, пробел, дефис или апостроф";
                return false;
            }

            return true;
        }

        private bool TryParseDate(string? input, string fieldName, out DateOnly date)
        {

            string[] formats = new[] { "yyyy-MM-dd", "dd.MM.yyyy", "dd-MM-yyyy", "yyyy.MM.dd" };
            var ok = DateOnly.TryParseExact(input, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
            if (!ok)
            {
                ShowError($"{fieldName}: формат yyyy-MM-dd (также принимаются dd.MM.yyyy, dd-MM-yyyy)");
            }
            return ok;
        }

        private void FillInputsFromModel()
        {
            this.FindControl<TextBox>("FullNameBox").Text = _model.FullName ?? string.Empty;
            this.FindControl<TextBox>("BirthBox").Text = _model.BirthDate.ToString("yyyy-MM-dd");
            this.FindControl<TextBox>("HireBox").Text = _model.HireDate.ToString("yyyy-MM-dd");
            this.FindControl<TextBox>("FireBox").Text = _model.FireDate?.ToString("yyyy-MM-dd") ?? string.Empty;
            this.FindControl<TextBox>("DeptBox").Text = _model.DepartmentId?.ToString() ?? string.Empty;
            this.FindControl<TextBox>("PosBox").Text = _model.PositionId?.ToString() ?? string.Empty;
        }

        private void AttachLiveValidation()
        {
            var fullNameBox = this.FindControl<TextBox>("FullNameBox");
            var birthBox = this.FindControl<TextBox>("BirthBox");
            var hireBox = this.FindControl<TextBox>("HireBox");
            var fireBox = this.FindControl<TextBox>("FireBox");
            var deptBox = this.FindControl<TextBox>("DeptBox");
            var posBox = this.FindControl<TextBox>("PosBox");

            fullNameBox.TextChanged += (_, __) =>
            {
                SanitizeFullName(fullNameBox);
                UpdateNameTooltip(fullNameBox);
            };

            void DateChanged(object? s, EventArgs e)
            {
                var tb = (TextBox)s!;
                SanitizeDateInput(tb);
                UpdateDateTooltip(tb);
            }

            birthBox.TextChanged += DateChanged;
            hireBox.TextChanged += DateChanged;
            fireBox.TextChanged += DateChanged;

            void DigitsChanged(object? s, EventArgs e)
            {
                var tb = (TextBox)s!;
                SanitizeDigits(tb);
                UpdateDigitsTooltip(tb);
            }

            deptBox.TextChanged += DigitsChanged;
            posBox.TextChanged += DigitsChanged;
        }

        private static void SanitizeFullName(TextBox tb)
        {
            var text = tb.Text ?? string.Empty;
            var filtered = new string(text.Where(c => char.IsLetter(c) || c == ' ' || c == '-' || c == '\'').ToArray());
            if (!string.Equals(text, filtered, StringComparison.Ordinal))
            {
                var caret = tb.CaretIndex;
                tb.Text = filtered;
                tb.CaretIndex = Math.Min(caret, filtered.Length);
            }
        }

        private static void SanitizeDigits(TextBox tb)
        {
            var text = tb.Text ?? string.Empty;
            var filtered = new string(text.Where(char.IsDigit).ToArray());
            if (!string.Equals(text, filtered, StringComparison.Ordinal))
            {
                var caret = tb.CaretIndex;
                tb.Text = filtered;
                tb.CaretIndex = Math.Min(caret, filtered.Length);
            }
        }

        private static void SanitizeDateInput(TextBox tb)
        {
            var raw = tb.Text ?? string.Empty;         
            var filtered = new string(raw.Where(c => char.IsDigit(c) || c == '-').ToArray());
            filtered = filtered.Replace("--", "-");
            filtered = filtered.Length > 10 ? filtered.Substring(0, 10) : filtered;

            // Автоформат: yyyy-MM-dd
            var digits = new string(filtered.Where(char.IsDigit).ToArray());
            var result = digits;
            if (digits.Length > 4)
            {
                result = digits.Insert(4, "-");
            }
            if (digits.Length > 6)
            {
                result = result.Insert(7, "-");
            }
            result = result.Length > 10 ? result.Substring(0, 10) : result;

            if (!string.Equals(tb.Text, result, StringComparison.Ordinal))
            {
                var caret = tb.CaretIndex;
                tb.Text = result;
                tb.CaretIndex = Math.Min(caret + 1, result.Length);
            }
        }

        private static void UpdateNameTooltip(TextBox tb)
        {
            var text = tb.Text ?? string.Empty;
            string? tip = null;
            if (string.IsNullOrWhiteSpace(text))
                tip = "ФИО обязательно";
            else if (text.Any(char.IsDigit))
                tip = "В ФИО нельзя использовать цифры";
            else if (!text.All(c => char.IsLetter(c) || c == ' ' || c == '-' || c == '\''))
                tip = "Допустимы только буквы, пробел, дефис, апостроф";

            ToolTip.SetTip(tb, tip);
        }

        private static void UpdateDateTooltip(TextBox tb)
        {
            var text = tb.Text ?? string.Empty;
            if (text.Length == 0)
            {
                ToolTip.SetTip(tb, null);
                return;
            }
            if (DateOnly.TryParseExact(text, new[] { "yyyy-MM-dd", "dd.MM.yyyy", "dd-MM-yyyy", "yyyy.MM.dd" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                ToolTip.SetTip(tb, null);
            else
                ToolTip.SetTip(tb, "Формат yyyy-MM-dd (или dd.MM.yyyy)");
        }

        private static void UpdateDigitsTooltip(TextBox tb)
        {
            var text = tb.Text ?? string.Empty;
            if (text.Length == 0 || text.All(char.IsDigit))
                ToolTip.SetTip(tb, null);
            else
                ToolTip.SetTip(tb, "Разрешены только цифры");
        }

        private void OnCancelClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Close(null);
        }

        private void OnSaveClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var fullName = this.FindControl<TextBox>("FullNameBox").Text?.Trim();
            var birthStr = this.FindControl<TextBox>("BirthBox").Text?.Trim();
            var hireStr = this.FindControl<TextBox>("HireBox").Text?.Trim();
            var fireStr = this.FindControl<TextBox>("FireBox").Text?.Trim();
            var deptStr = this.FindControl<TextBox>("DeptBox").Text?.Trim();
            var posStr = this.FindControl<TextBox>("PosBox").Text?.Trim();

            if (!ValidateFullName(fullName, out var nameError))
            {
                ShowError(nameError);
                return;
            }

            if (!TryParseDate(birthStr, "Дата рождения", out var birth)) return;

            if (!TryParseDate(hireStr, "Дата приема", out var hire)) return;

            DateOnly? fire = null;
            if (!string.IsNullOrEmpty(fireStr))
            {
                if (!TryParseDate(fireStr, "Дата увольнения", out var f)) return;
                fire = f;
            }

            int? deptId = null;
            if (!string.IsNullOrEmpty(deptStr))
            {
                if (!int.TryParse(deptStr, out var d))
                {
                    ShowError("Отдел Id должен быть числом");
                    return;
                }
                deptId = d;
            }

            int? posId = null;
            if (!string.IsNullOrEmpty(posStr))
            {
                if (!int.TryParse(posStr, out var p))
                {
                    ShowError("Должность Id должен быть числом");
                    return;
                }
                posId = p;
            }

            _model.FullName = fullName;
            _model.BirthDate = birth;
            _model.HireDate = hire;
            _model.FireDate = fire;
            _model.DepartmentId = deptId;
            _model.PositionId = posId;

            Close(_model);
        }
    }
} 