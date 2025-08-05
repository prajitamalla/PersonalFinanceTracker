using System.Globalization;

namespace PersonalFinanceTracker.Converters
{
    public class TransactionIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is decimal amount)
                return amount >= 0 ? "income.png" : "expense.png";
            return "transaction.png";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}