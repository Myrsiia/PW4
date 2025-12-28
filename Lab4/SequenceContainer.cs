using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    public class SequenceContainer
    {
        public List<Sequence> Sequences { get; private set; }

        public SequenceContainer()
        {
            Sequences = new List<Sequence>();
        }

        public void Add(Sequence sequence)
        {
            Sequences.Add(sequence);
        }

        public void Remove(int index)
        {
            if (index >= 0 && index < Sequences.Count)
            {
                Sequences.RemoveAt(index);
            }
        }

        public string GetInfo()
        {
            if (Sequences.Count == 0)
                return "Контейнер порожній";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Кількість послідовностей: {Sequences.Count}");
            sb.AppendLine("------------------------");

            for (int i = 0; i < Sequences.Count; i++)
            {
                sb.AppendLine($"{i + 1}. {Sequences[i].GetInfo()}");
            }

            return sb.ToString();
        }

        public string CalculateAllSums(int n)
        {
            if (Sequences.Count == 0)
                return "Контейнер порожній";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Сума перших {n} членів для всіх послідовностей:");
            sb.AppendLine("--------------------------------------------");

            double totalSum = 0;
            for (int i = 0; i < Sequences.Count; i++)
            {
                double sum = Sequences[i].GetSum(n);
                totalSum += sum;
                sb.AppendLine($"{i + 1}. {Sequences[i].Name}: {sum}");
            }

            sb.AppendLine("--------------------------------------------");
            sb.AppendLine($"Загальна сума всіх послідовностей: {totalSum}");

            return sb.ToString();
        }

        public void SortByName()
        {
            for (int i = 0; i < Sequences.Count - 1; i++)
            {
                for (int j = 0; j < Sequences.Count - 1 - i; j++)
                {
                    if (string.Compare(Sequences[j].Name, Sequences[j + 1].Name) > 0)
                    {
                        Sequence temp = Sequences[j];
                        Sequences[j] = Sequences[j + 1];
                        Sequences[j + 1] = temp;
                    }
                }
            }
        }
        public string GetStatisticsText()
        {
            if (Sequences.Count == 0)
            {
                return "Контейнер порожній";
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Статистика послідовностей");
            sb.AppendLine($"Дата: {DateTime.Now}");
            sb.AppendLine(new string('=', 40));
            sb.AppendLine();

            sb.AppendLine($"Загальна кількість: {Sequences.Count}");
            sb.AppendLine();

            for (int i = 0; i < Sequences.Count; i++)
            {
                sb.AppendLine($"{i + 1}. {Sequences[i].GetInfo()}");
                sb.AppendLine($"   Сума перших 10 членів: {Sequences[i].GetSum(10):F2}");
                sb.AppendLine($"   Сума перших 20 членів: {Sequences[i].GetSum(20):F2}");
                sb.AppendLine();
            }

            return sb.ToString();
        }
        public void SaveStatisticsToFile(string filePath)
        {
            string text = GetStatisticsText();
            System.IO.File.WriteAllText(filePath, text);
        }

    }
}
