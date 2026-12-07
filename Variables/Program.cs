namespace Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int : 32비트 정수형 변수
            Console.WriteLine("int 타입의 최댓값 " + int.MaxValue + "이고 \n 최속값은 " + int.MinValue + "입니다.");

            int max = int.MaxValue;
            max = max + 1;
            Console.WriteLine("int 타입의 최댓값 +1은 " + max + "입니다.");

            Console.Write("원하는 분당 회전수를 입력해주세요 : ");
            if (int.TryParse(Console.ReadLine(), out int rpm))
            {
                Console.WriteLine("당신이 원하는 분당 회전수는" + rpm + "입니까?");
            }

            //float : 32비트 실수형 변수
            //최대 표현 자릿수 7자리
            float mpa = 0.1f;
            //double mpa2 = 0.1d; 64비트 실수형
            //최대 표현 자릿수 15자리
            //mpa += 0.2f;
            //mpa -= 0.2f;
            //mpa *= 0.2f;
            //mpa /= 0.2f;
     
            Console.WriteLine("0.1 + 0.2는 0.3입니까? =>" + (mpa == 0.3f));

            //비교 연산자
            int iA = 5;
            int iB = 3;
            int iC = 4;
            Console.WriteLine(iA==iB);
            Console.WriteLine(iA != iB);
            Console.WriteLine(iA > iB);
            Console.WriteLine(iA >= iB);
            Console.WriteLine(iA < iB);
            Console.WriteLine(iA <= iB);
            //논리 연산자
            Console.WriteLine(iA > iB && iA > iC);
            Console.WriteLine(iA > iB || iA > iC);
            Console.WriteLine(!(iA > iB));

        }
    }
}