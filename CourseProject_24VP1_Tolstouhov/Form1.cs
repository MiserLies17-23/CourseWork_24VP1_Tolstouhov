using System;
using System.Collections.Generic;
using System.Windows.Forms;


namespace CourseProject_24VP1_Tolstouhov
{
    public partial class Form1 : Form
    {
        private readonly Random rnd; 
        private int n;
        private LinkedList<int> myList; // двусвязный список
        
        // Инициализация компонентов
        public Form1()
        {
            InitializeComponent();
            myList = new LinkedList<int>(); 
            rnd = new Random();
        }

        // Загрузка таблицы
        private void Form1_Load(object sender, EventArgs e)
        {
            DataInitializing();
        }

        // Инициализация строк таблицы
        private void DataInitializing()
        {
            dataGridView1.Rows.Add("Прямым обменом");
            dataGridView1.Rows.Add("Прямым включением");
            dataGridView1.Rows.Add("Прямым выбором");
        }
        
        // Обработчик событий для кнопки "сортировать"
        private void SortButton_Click(object sender, EventArgs e)
        {
            if (Check())
            {
                ErrorField.Clear();
                ClearChart();
                SortList();
            }
            else return;
            
        }

        // Метод проверки корректности введённых значений
        private bool Check()
        {
            if (Size.Value < 1)
            {
                ErrorField.Text = "Внимание! Размерность списка не может быть меньше единцы!";
                return false;
            }

            if (UnOrderlyRadioButton.Checked == false && OrderlyRadioButton.Checked == false
                && ReverseOrderedRadioButton.Checked == false && PartiallyOrderedRadioButton.Checked == false)
            {
                ErrorField.Text = "Внимание! Выберите тип упорядоченности!";
                return false;
            }

            if (PartiallyOrderedRadioButton.Checked && PercentOfSort.Value == 0)
            {
                ErrorField.Text = "Внимание! Не задан процент упорядоченности";
                return false;
            }
            return true;
        }

        // Метод выбора исходного типа упорядоченности массива
        private void ChangeTypeOfSort()
        {
            myList.Clear(); //copyList.Clear();
            n = (int)Size.Value;

            if (UnOrderlyRadioButton.Checked) UnOrderedLinkedList();
            if (OrderlyRadioButton.Checked) OrderedLinkedList();
            if (ReverseOrderedRadioButton.Checked) ReverseOrderedLinkedList();
            if (PartiallyOrderedRadioButton.Checked)
            {
                int percent = (int)PercentOfSort.Value;
                PercentOrderedLinkedList(percent);
            }
        }

        // Метод очистки графика 
        private void ClearChart()
        {
            chart1.Series[0].Points.Clear();
            chart1.Series[1].Points.Clear();
            chart1.Series[2].Points.Clear();

        }

        // Метод, инициализирующий сортировку списка
        private void SortList()
        {
            ChangeTypeOfSort(); // Заполняем список значениями согласно типу упорядоченности
            BubbleSorting();

            ChangeTypeOfSort(); // Обновляем список - из сортированного состояния возвращаем в исходное
            DirectInclusionSorting();

            ChangeTypeOfSort();
            SelectionSorting();
        }

        // Метод реализации неупорядоченного двусвязного списка
        private void UnOrderedLinkedList() 
        {
            for (int i = 0; i < n; i++) 
                myList.AddLast(rnd.Next(0, n));
        }

        // Метод реализации упорядоченного двусвязного списка
        private void OrderedLinkedList()
        {
            const int STEP = 3;
            int elem = rnd.Next(0, STEP);          
            for (int i = 0; i < n; i++)
            {
                myList.AddLast(elem);
                elem = rnd.Next(elem, elem+STEP);
            }
        }

        // Метод реализации упорядоченного в обратном порядке двусвязного списка
        private void ReverseOrderedLinkedList()
        {
            const int STEP = 3;
            int elem = rnd.Next(0, STEP);
            for (int i = 0; i < n; i++)
            {
                myList.AddFirst(elem);
                elem = rnd.Next(elem, elem + STEP);
            }
        }

        // Метод реализации частично упорядоченного двусвязного списка
        // Параметр - процент упорядоченности
        private void PercentOrderedLinkedList(int percent)
        {
            const int STEP = 3;
            int elem = rnd.Next(0, STEP);         
            for (int i = 0; i < n; i++)
            {
                myList.AddLast(elem);
                if (i / n >= percent / 100) elem = rnd.Next();
                else elem = rnd.Next(elem, elem + STEP);
            }
        }

        // Алгоритм сортировка прямым обменом
        private void BubbleSorting()
        {
            if (myList.Count <= 0) return;

            int[] percentOfSort = new int[10]; 
            int StartTime = Environment.TickCount;
            for (int i = 0; i < myList.Count - 1; i++)
            {
                LinkedListNode<int> current = myList.First;

                for (int j = 0; j < myList.Count - 1 - i; j++)
                {
                    if (current.Value > current.Next.Value) 
                        (current.Next.Value, current.Value) = (current.Value, current.Next.Value);
                    current = current.Next;
                }

                percentOfSort[(i * 10 / myList.Count)] = Environment.TickCount - StartTime;
            }
            PrintInformation(percentOfSort, 0);
        }

        // Алгоритм сортировки прямым включением 
        private void DirectInclusionSorting()
        {
            if (myList.Count <= 1) return;

            LinkedListNode<int> elem = myList.First.Next;

            int[] percentOfSort = new int[10];
            int StartTime = Environment.TickCount, i = 0;
            while (elem != null)
            {
                int currentValue = elem.Value;
                
                LinkedListNode<int> next = elem.Next;
                LinkedListNode<int> prev = elem.Previous;
                
                while (prev != null && prev.Value > currentValue) 
                    prev = prev.Previous;
                
                myList.Remove(elem);

                if (prev == null) myList.AddFirst(currentValue); 
                else myList.AddAfter(prev, currentValue);

                percentOfSort[i*10/(myList.Count + 1)] = Environment.TickCount - StartTime;
                i++;

                elem = next;
            }
            PrintInformation(percentOfSort, 1);
        }

        // Алгоритм сортировки прямым выбором
        private void SelectionSorting()
        {
            if (myList.Count <= 1) return;

            LinkedListNode<int> current = myList.First;

            int[] percentOfSort = new int[10];
            int StartTime = Environment.TickCount, i = 0;
            while (current != null)
            {
                LinkedListNode<int> min = current;
                LinkedListNode<int> elem = current.Next;
                
                while (elem != null)
                {
                    if (elem.Value < min.Value) min = elem;
                    elem = elem.Next;
                }
                
                if (min != null)
                    (min.Value, current.Value) = (current.Value, min.Value);

                percentOfSort[i * 10 / (myList.Count + 1)] = Environment.TickCount - StartTime;
                i++;

                current = current.Next;
            }
            PrintInformation(percentOfSort, 2);
        }

        // Метод для вывода информации в графической и табличной форме
        private void PrintInformation(int[] m, int series)
        {
            chart1.Series[series].Points.AddXY(0, 0);
            for (int i = 0; i < 10; i++)
            {
                chart1.Series[series].Points.AddXY((i + 1) * 10, m[i]);
                dataGridView1.Rows[series].Cells[i + 1].Value = m[i];
            }
        }


        // Обработчик событий для кнопки "выход"
        private void ExitButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}