namespace RequestProcessingPipeline
{
    public class FromHundredToThousandMiddleware
    {
        private readonly RequestDelegate _next;

        public FromHundredToThousandMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            string? token = context.Request.Query["number"];
            try
            {
                int number = Math.Abs(Convert.ToInt32(token));

                if (number < 100 || number >= 1000)
                {
                    await _next(context);
                    return;
                }

                if (number == 100)
                {
                    await context.Response.WriteAsync("Your number is one hundred");
                    return;
                }

                int hundreds = number / 100;
                int remainder = number % 100;

                string[] HundredsNames =
                {
                    "one hundred", "two hundred", "three hundred", "four hundred", "five hundred",
                    "six hundred", "seven hundred", "eight hundred", "nine hundred"
                };

                if (remainder == 0)
                {
                    await context.Response.WriteAsync("Your number is " + HundredsNames[hundreds - 1]);
                }
                else
                {
                    context.Session.SetString("number_prefix", HundredsNames[hundreds - 1] + " ");
                    context.Request.QueryString = new QueryString("?number=" + remainder);
                    await _next(context);
                }
            }
            catch
            {
                await context.Response.WriteAsync("Incorrect parameter");
            }
        }
    }
}

