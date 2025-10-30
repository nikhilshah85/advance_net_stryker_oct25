namespace _1_async_await
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        #region UI
        private void button1_Click(object sender, EventArgs e)
        {
            ProcessFile();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ProcessFile2();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ProcessFile3();
        }

        #endregion

        #region Methods
        public async void ProcessFile()
        {
            label1.Text = "Work Started";
            await Task.Delay(30000);
            label1.Text = "Work Completed";

        }

        public async void ProcessFile2()
        {
            label2.Text = "Work Started";
            await Task.Delay(30000);
            label2.Text = "Work Completed";
        }

        public async void ProcessFile3()
        {
            label3.Text = "Work Started";
            await Task.Delay(30000);
            label3.Text = "Work Completed";
        }
        #endregion


        #region Void Method
        public void ProcessFile4()
        {
            label4.Text = "Work Started";
            Thread.Sleep(30000);
            label4.Text = "Work Completed";
        }

        private async void button4_Click_1(object sender, EventArgs e)
        {
            Task myTask = new Task(ProcessFile4);
            myTask.Start();
            await myTask;
            //ProcessFile4();
        }
        #endregion






        #region Return a type / value
        private  void button5_Click(object sender, EventArgs e)
        {
            Task<int> myTask = new Task<int>(ProcessFile5);
            myTask.Start();           
            label5.Text = myTask.Result.ToString();
          //  await myTask;
        }

        public int ProcessFile5()
        {
            label5.Text = "Work Started";
            Thread.Sleep(30000);
            label5.Text = "Work Completed";
            return 10;
        }
        #endregion





        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            //1
            // ProcessFile();
            // ProcessFile2();
            // ProcessFile3();

            //2
            Task t1 = new Task(ProcessFile);
            Task t2 = new Task(ProcessFile2);
            Task t3 = new Task(ProcessFile3);
            t1.Start();
            t2.Start();
            t3.Start();
            Task.WaitAll(t1, t2, t3);

        }

        CancellationTokenSource _token;
        public async void ProcessFile7(CancellationToken token)
        {
            label7.Text = "Work Started";
           // Thread.Sleep(30000,token);
           await Task.Delay(30000,token);
            label7.Text = "Work Completed";
            if (token.IsCancellationRequested)
            {
                //write some clean up code, like close the file, dispose the database connection, dispose the stream etc
                token.ThrowIfCancellationRequested();
            }
        }

       

        private async void button7_Click(object sender, EventArgs e)
        {
            _token = new CancellationTokenSource();
            var token = _token.Token;

            try
            {
                Task t1 = new Task(() => ProcessFile7(token), token);
               t1.Start();
                await t1;
            }
            catch (OperationCanceledException exp)
            {
                label7.Text = "Work Cancelled";
               // MessageBox.Show("Work is cancelled");
            }
            finally
            {
                _token.Dispose();
            }              


        }

        private void button8_Click(object sender, EventArgs e)
        {
            _token.Cancel();
        }
    }
}
