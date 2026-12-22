namespace DelegatesAndLINQ
{
    public delegate double DiscountStrategy(double price);

    public static class Discount
    {
        public static double FestivalDiscount(double price) => price * .80;
        public static double SeasonalDiscount(double price) => price * .90;
        public static double NoDiscount(double price) => price;
    }

    public static class Pricing
    {
        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)=> strategy(originalPrice);
    }
}