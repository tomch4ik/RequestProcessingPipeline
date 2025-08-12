namespace RequestProcessingPipeline
{
    public class FromThousandToHundredThousandMiddleware
    {
        private readonly RequestDelegate _next;

        public FromThousandToHundredThousandMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            string? token = context.Request.Query["number"];
            try
            {
                int number = Math.Abs(Convert.ToInt32(token));

                if (number < 1000 || number > 100000)
                {
                    await _next(context);
                    return;
                }

                if (number == 1000)
                {
                    await context.Response.WriteAsync("Your number is one thousand");
                    return;
                }

                if (number == 100000)
                {
                    await context.Response.WriteAsync("Your number is one hundred thousand");
                    return;
                }

                int thousands = number / 1000;
                int remainder = number % 1000;

                string thousandsText = ConvertBelowThousand(thousands) + " thousand";

                if (remainder == 0)
                {
                    await context.Response.WriteAsync("Your number is " + thousandsText);
                }
                else
                {
                    context.Session.SetString("number_prefix", thousandsText + " ");
                    context.Request.QueryString = new QueryString("?number=" + remainder);
                    await _next(context);
                }
            }
            catch
            {
                await context.Response.WriteAsync("Incorrect parameter");
            }
        }

        private string ConvertBelowThousand(int number)
        {
            string[] Ones = { "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            string[] Tens = { "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };
            string[] Teens = { "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };

            if (number < 10) return Ones[number - 1];
            if (number == 10) return "ten";
            if (number > 10 && number < 20) return Teens[number - 11];
            if (number < 100)
            {
                if (number % 10 == 0) return Tens[number / 10 - 1];
                return Tens[number / 10 - 1] + " " + Ones[number % 10 - 1];
            }
            if (number % 100 == 0) return Ones[number / 100 - 1] + " hundred";
            return Ones[number / 100 - 1] + " hundred " + ConvertBelowThousand(number % 100);
        }
    }
}

