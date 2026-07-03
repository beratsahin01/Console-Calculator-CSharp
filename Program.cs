
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace calculator
{
    class Program
    {
        static void Main(String[] args)
        {
            List<double> nums = new List<double>();
            List<char> signs = new List<char>();
           
            Console.WriteLine("Yapmak istediginiz işlemi giriniz: ");

            string operation = Console.ReadLine() ?? "";

            string[] operationTokens = Regex.Split(operation, @"([+\-*/])");

            foreach (string token in operationTokens)
            {
                if (string.IsNullOrWhiteSpace(token)) continue;

                if (token == "+" || token == "-" || token == "*" || token == "/")
                {
                    signs.Add(Convert.ToChar(token));
                }
                else
                {
                    nums.Add(Double.Parse(token));
                }


            }
            Console.WriteLine("Sonuç: " + Calculate(nums, signs));



        }
        static double Calculate(List<double> nums, List<char> signs)
        {
            for (int i = 0; i < signs.Count; i++)
            {
                if (signs[i] == '*' || signs[i] == '/')
                {
                    if (signs[i] == '*')
                    {
                        nums[i] = nums[i] * nums[i + 1];
                    }
                    else if (signs[i] == '/')
                    {

                        if (nums[i + 1] == 0)
                        {
                            Console.WriteLine("Bir sayıyı sıfıra bölemezsiniz!");
                            return double.NaN;
                        }
                        nums[i] = nums[i] / nums[i + 1];
                    }


                    nums.RemoveAt(i + 1);
                    signs.RemoveAt(i);


                    i--;
                }
            }
            double result = nums[0];
            for (int i = 0; i < signs.Count; i++)
            {
                if (signs[i] == '+')
                {
                    result += nums[i + 1];
                }
                else if (signs[i] == '-')
                {
                    result -= nums[i + 1];
                }
            }
            return result;
        }
    }
}