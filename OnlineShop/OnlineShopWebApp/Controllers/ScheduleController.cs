using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;  // для SelectList
using OnlineShopWebApp.Models;
using OnlineShopWebApp.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;

public class ScheduleController : Controller
{
    private static readonly string[] AvailableShifts =
        { "Первая смена", "Вторая смена", "Отгул", "Больничный" };

    private static readonly List<string> Doctors = new List<string>
    {
        "Иванов И.И.", "Петров П.П.", "Сидоров С.С.", "Кузнецова А.А."
    };

    [HttpGet]
    public IActionResult Index()
    {
        var model = new ScheduleViewModel
        {
            Year = DateTime.Today.Year,
            Month = DateTime.Today.Month,
            DoctorSelections = Doctors.Select(name => new DoctorShiftSelection
            {
                DoctorName = name,
                SelectedShift = "Первая смена"
            }).ToList()
        };

        // Передаем SelectList в ViewData
        model.ShiftsList = new SelectList(AvailableShifts);

        return View(model);
    }

    [HttpPost]
    public IActionResult Index(ScheduleViewModel model)
    {
        // Убедимся, что получили 4 врача и смены
        if (model.DoctorSelections == null || model.DoctorSelections.Count != 4)
        {
            ModelState.AddModelError("", "Требуется выбрать всех 4 врачей.");
            return View(model);
        }

        // Возьмём год и месяц — если не заданы, установим текущий
        if (model.Year < 2000 || model.Year > 2100)
            model.Year = DateTime.Today.Year;
        if (model.Month < 1 || model.Month > 12)
            model.Month = DateTime.Today.Month;

        var daysInMonth = DateTime.DaysInMonth(model.Year, model.Month);
        var resultSchedule = new List<DoctorDaySchedule>();

        for (int i = 0; i < model.DoctorSelections.Count; i++)
        {
            var doctor = model.DoctorSelections[i];
            string initialShift = doctor.SelectedShift;

            for (int day = 1; day <= daysInMonth; day++)
            {
                var currentDate = new DateTime(model.Year, model.Month, day);
                string shiftForDay = CalculateShift(
                    initialShift,
                    currentDate,
                    resultSchedule.Where(d => d.DoctorName == doctor.DoctorName).ToList()
                );

                resultSchedule.Add(new DoctorDaySchedule
                {
                    DoctorName = doctor.DoctorName,
                    Date = currentDate,
                    Shift = shiftForDay
                });
            }
        }

        model.MonthlySchedule = resultSchedule;

        // Инициализация списка смен для отображения в форме выбора смен
        model.ShiftsList = new SelectList(AvailableShifts);

        return View(model);
    }

    private string CalculateShift(string initialShift, DateTime date, List<DoctorDaySchedule> currentSchedule)
    {
        if (initialShift == "Отгул" || initialShift == "Больничный")
            return initialShift; // если изначально выходной — вся хроника выходная

        // Логика по задачке:

        // В субботу всегда первая смена
        if (date.DayOfWeek == DayOfWeek.Saturday)
            return "Первая смена";
        // Если на первое число месяца смена - половина расписания — подменяем по правилу чередования
        // Если дата == 1 => возвращаем initialShift (можно заменить в вызывающей части), иначе считаем:

        if (date.Day == 1)
            return initialShift;

        // Ищем день недели пятницы предыдущей недели (на которую смогли посмотреть)
        // Для простоты реализуем правило: если пятница была первая смена, то понедельник вторая смена

        var dayPrev = date.AddDays(-1);
        var doctorSchedulePrev = currentSchedule.FirstOrDefault(s => s.Date == dayPrev);

        if (dayPrev.DayOfWeek == DayOfWeek.Friday && doctorSchedulePrev != null)
        {
            if (doctorSchedulePrev.Shift == "Первая смена")
            {
                // Если сегодня понедельник - вторая смена
                if (date.DayOfWeek == DayOfWeek.Monday)
                    return "Вторая смена";
            }
        }

        // Если вчера была первая смена — сегодня вторая
        if (doctorSchedulePrev != null)
        {
            if (doctorSchedulePrev.Shift == "Первая смена")
                return "Вторая смена";
            if (doctorSchedulePrev.Shift == "Вторая смена")
                return "Первая смена";
            if (doctorSchedulePrev.Shift == "Вторая смена")
                return "Вторая смена";
            if (doctorSchedulePrev.Shift == "Первая смена")
                return "Первая смена";
        }

        // По умолчанию — первая смена
        return "Первая смена";

    }
}
    
