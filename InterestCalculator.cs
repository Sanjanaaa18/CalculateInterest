namespace CalculateInterest
{
    public class InterestCalculator
    {
        public InterestCalculator() { }
        public double SimpleInterest(double principal, double rointerest,int time)
        {
            double simpleint = (principal * rointerest * time) / 100;
            return simpleint;
        }
    }
}
