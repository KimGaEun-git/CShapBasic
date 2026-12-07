namespace CShapBasic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ctr + K + C 선택 영역 주석 처리
            //Ctr + K + U 선택 영역 주석 해제
            // /* */ 원하는 영역 주석 처리
            // Alt+화살표 위아래로 걍 누르면 줄바꿈 됨
            // Shift + Alt + 방향키 블록 선택 

            //Console.Write(""); => 화면에 문자열 출력 후 커서 유지
            //Console.WriteLine(""); => 화면에 문자열 출력 후 커서 다음줄
            //Console.ReadLine(); => 키보드 입력을 기다린 뒤 enter키 기준으로 입력 받음
            //Console.Clear(); => 화면 지우기

            Console.WriteLine("안녕하세요. 당신의 이름은 무엇입니까?");
            string name = Console.ReadLine();
            Console.Clear();
            Console.Write("반갑습니다 " + name + "님");
            Console.ReadLine();
            
        }
    }
}
