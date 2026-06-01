using System;
using System.Collections.Generic;

namespace CourseWorkApp.Models
{
    // 3.7 Собственные интерфейсы
    public interface IComparable<T>
    {
        int CompareTo(T other);
    }

    public interface IEnumerable<T>
    {
        IEnumerator<T> GetEnumerator();
    }

    public interface ISortable<T>
    {
        void Sort(string propertyName, bool ascending = true);
    }

    public interface IExportable
    {
        string ExportToJson();
        string ExportToCsv();
        string ExportToXml();
    }

    public interface IValidatable
    {
        bool Validate(out List<string> errors);
    }

    // Встроенные интерфейсы (реализуются в классах)
    // IComparable, IEnumerable, IDisposable и т.д.
}
