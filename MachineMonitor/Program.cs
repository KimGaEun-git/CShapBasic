namespace MachineMonitor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* //설비 모니터링 시스템 출력
             Console.WriteLine("==== 설비 모니터링 시스템 ====");
             //설비이름 입력받기
             Console.Write("설비 이름 : ");
             string name = Console.ReadLine();
             //설비번호 입력받기
             Console.Write("설비 번호 : ");
             string num = Console.ReadLine();
             //[등록] 번호 이름 메시지 출력
             //Console.WriteLine("[등록] " + num + " " + name);
             Console.WriteLine($"[등록] {num} {name}");

             Console.WriteLine("---- 사양 카드 ----");
             Console.WriteLine($"설비 : {num} {name}");
             Console.Write("최대 회전수 : ");
             int rpm;
             double radius;
             while (!int.TryParse(Console.ReadLine(), out rpm))
             {
                 Console.Write("잘못 입력하셨습니다. 다시 입력해주세요");
             }
             Console.Write("공작물 지름 : ");

             while (!double.TryParse(Console.ReadLine(), out radius))
             {
                 Console.Write("잘못 입력하셨습니다. 다시 입력해주세요");
             }
             Console.WriteLine($"절삭 속도 : {Math.PI * rpm * radius / 1000:F2}m/min"); */

            //처음에 설비 명령을 내려주세요(1:기동, 2:정지, 3:점검모드, 잘못된 명령) 라는 문구뜸
            ///숫자 1-3중에서 하나를 입력받음.
            //1을 누르면 설비기동하겠습니다. 라는 메세지가 뜸
            //2를 누르면 설비 정지시키겠습니다. 라는 메세지가 뜸
            //3을 누르면 점검 모드로 돌아갑니다. 라는 메세지가 뜸
            //1,2,3외에는 잘못된 명령임.이라는 메세지 뜸--Switch default문 이용하면 되겠지. 1,2,3을 case로 각각 만들고 나머지는 default로 하면 되겠지.
            Console.WriteLine("설비 명령을 내려주세요(1:기동, 2:정지, 3:점검모드, 잘못된 명령)");
            Console.Write("명령 입력: ");
            string input = Console.ReadLine();

            int command;
            int.TryParse(input, out command);

            switch (command)
            {
                case 1:
                    Console.WriteLine("설비기동하겠습니다.");
                    break;
                case 2:
                    Console.WriteLine("설비 정지시키겠습니다.");
                    break;
                case 3:
                    Console.WriteLine("점검 모드로 돌아갑니다.");
                    break;
                
                default:
                    Console.WriteLine("잘못된 명령임.");
                    break;
            }

            //온도와 진동으로 설비 상태를 판정합니다.
            //1. 베어링 온도와 진동(mm/s) 입력받기. 얘네 둘다 실수로 하면 되지.
            //2. 위험(온도>=90또는 진동>=7.1)이라는 메세지 뜸
            //3.메세지 출력(현재 온도와 진동 수치를 출력하기)
            Console.Write("베어링 온도(°C)를 입력하세요: ");
            string tempInput = Console.ReadLine();
            if (!double.TryParse(tempInput, out double temp))
            {
                Console.WriteLine("온도는 올바른 숫자로 입력해주세요.");
                return;
            }

            Console.Write("진동(mm/s)을 입력하세요: ");
            string vibrationInput = Console.ReadLine();
            if (!double.TryParse(vibrationInput, out double vibration))
            {
                Console.WriteLine("진동은 올바른 숫자로 입력해주세요.");
                return;
            }

            if (temp >= 90 || vibration >= 7.1)
            {
                Console.WriteLine("위험");
            }
            else
            {
                Console.WriteLine("정상");
            }

            Console.WriteLine($"현재 온도: {temp} °C, 현재 진동: {vibration} mm/s");

        }
    }
}