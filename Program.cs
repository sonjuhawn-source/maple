// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

string name1 = "에레브";
string name2 = "노바";
string name3 = "프레이";
string name4 = "루시드";
string name5 = "윌";
int level1 = 250;
int level2 = 180;
int level3 = 220;
int level4 = 195;
int level5 = 210;

Console.WriteLine($"{name1}, {level1}");
Console.WriteLine($"{name2}, {level2}");
Console.WriteLine($"{name3}, {level3}");
Console.WriteLine($"{name4}, {level4}");
Console.WriteLine($"{name5}, {level5}");
float avg = 0;

avg = (level1 + level2 + level3 + level4 + level5) / (float)5;

string maxname;
int maxlevel;
if(level1 > level2)
{
    if(level1 > level3)
    {
        ---
    }
}
else
{
    if(level2 > level3)
    {
        ---
    }
}


string[] name = new string[]{ "에레브", "노바", "프레이", "루시드", "윌" };
int[] level = new int[]{ 250, 180, 220, 195, 210 };

for(int i = 0; i < name.Length; i++)
{
    Console.WriteLine(name[i], level[i]);
}

avg = 0;
for( int i = 0;i < level.Length; i++)
{
    avg += level[i];
}
Console.WriteLine($"평균: {avg / (float)level.Length:F1}");

int max = 0;
int index = 0;
for( int i = 0;i < level.Length; i++)
{
    if(max < level[i])
    {
        max = level[i];
        index = i;
    }
}

Console.WriteLine($"최고레벨 길드원: {name[index]}, 레벨: {max}");
