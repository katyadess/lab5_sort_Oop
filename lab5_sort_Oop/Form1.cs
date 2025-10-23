using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;


namespace lab5_sort_Oop
{
    public partial class Form1 : Form
    {

        int[] array;
        Random rnd = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int N = (int)(20 + 0.6 * 26);
            array = new int[N];

            for (int i = 0; i < N; i++)
                array[i] = rnd.Next(10, 101);

            listBoxOriginal.Items.Clear();
            int groupSize = 25; 
            for (int i = 0; i < array.Length; i += groupSize)
            {
                var group = array.Skip(i).Take(groupSize);
                listBoxOriginal.Items.Add(string.Join(", ", group));
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Stopwatch sw = Stopwatch.StartNew();
            SelectionSort(array);
            sw.Stop();

            listBoxSorted.Items.Clear();
            int groupSize = 25;
            for (int i = 0; i < array.Length; i += groupSize)
            {
                var group = array.Skip(i).Take(groupSize);
                listBoxSorted.Items.Add(string.Join(", ", group));
            }

            lblTimeSort.Text = $"Sorting time: {sw.ElapsedTicks} ticks";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (array == null)
            {
                MessageBox.Show("Generate the array first!");
                return;
            }

            if (!int.TryParse(txtKey.Text, out int key))
            {
                MessageBox.Show("Enter a valid number!");
                return;
            }

            Stopwatch sw1 = Stopwatch.StartNew();
            int countSeq = SequentialSearch(array, key);
            sw1.Stop();

            Stopwatch sw2 = Stopwatch.StartNew();
            int countBin = BinarySearchCount(array, key);
            sw2.Stop();

            lblResult.Text = $"Sequential: {countSeq} times ({sw1.ElapsedTicks} ticks)\n" +
                             $"Binary: {countBin} times ({sw2.ElapsedTicks} ticks)";
        }

        void SelectionSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[min])
                        min = j;
                }
                int temp = arr[min];
                arr[min] = arr[i];
                arr[i] = temp;
            }
        }

        int SequentialSearch(int[] arr, int key)
        {
            return arr.Count(x => x == key);
        }


        int BinarySearchCount(int[] arr, int key)
        {
            int count = 0;
            int left = 0, right = arr.Length - 1;

            while (left <= right)
            {
                int mid = (left + right) / 2;

                if (arr[mid] == key)
                {
                    count++;
                    int l = mid - 1;
                    while (l >= 0 && arr[l--] == key) count++;
                    int r = mid + 1;
                    while (r < arr.Length && arr[r++] == key) count++;
                    break;
                }
                else if (arr[mid] < key)
                    left = mid + 1;
                else
                    right = mid - 1;
            }

            return count;
        }
    }
}
