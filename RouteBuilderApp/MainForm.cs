using RouteBuilderApp.Builder;

namespace RouteBuilderApp
{
    public class MainForm : Form
    {
        ComboBox cbFrom = new ComboBox();
        ComboBox cbTo = new ComboBox();
        ComboBox cbPriority = new ComboBox();
        Button btnStep = new Button();
        Button btnAll = new Button();
        Button btnReset = new Button();
        ListBox lbSteps = new ListBox();
        TextBox txtLog = new TextBox();
        TextBox txtRoute = new TextBox();

        ListBox lbRoutes = new ListBox();
        Button btnClone = new Button();
        TextBox txtStop = new TextBox();
        Button btnAddStop = new Button();
        TextBox txtSelected = new TextBox();

        RouteDirector director = new RouteDirector();
        IRouteBuilder builder;
        int currentStep = 0;

        List<Route> routes = new List<Route>();
        List<string> names = new List<string>();
        int routeCounter = 0;
        int copyCounter = 0;

        public MainForm()
        {
            Text = "Будівельник і Прототип маршруту";
            ClientSize = new Size(1190, 620);
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterScreen;

            AddLabel("Звідки:", 20, 20);
            cbFrom.SetBounds(120, 17, 180, 28);
            cbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFrom.Items.AddRange(Cities.Names);
            cbFrom.SelectedIndex = 0;

            AddLabel("Куди:", 20, 60);
            cbTo.SetBounds(120, 57, 180, 28);
            cbTo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTo.Items.AddRange(Cities.Names);
            cbTo.SelectedIndex = 1;

            AddLabel("Пріоритет:", 20, 100);
            cbPriority.SetBounds(120, 97, 180, 28);
            cbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPriority.Items.AddRange(new string[] { "Швидше", "Краща дорога", "Коротше" });
            cbPriority.SelectedIndex = 0;

            btnStep.SetBounds(20, 145, 280, 36);
            btnStep.Text = "Наступний крок";
            btnStep.Click += BtnStep_Click;

            btnAll.SetBounds(20, 187, 280, 36);
            btnAll.Text = "Побудувати повністю";
            btnAll.Click += BtnAll_Click;

            btnReset.SetBounds(20, 229, 280, 36);
            btnReset.Text = "Новий маршрут";
            btnReset.Click += BtnReset_Click;

            AddLabel("Кроки директора:", 20, 280);
            lbSteps.SetBounds(20, 305, 280, 170);
            for (int i = 0; i < RouteDirector.StepNames.Length; i++)
                lbSteps.Items.Add((i + 1) + ". " + RouteDirector.StepNames[i]);

            AddLabel("Хід виконання (Builder):", 320, 20);
            txtLog.SetBounds(320, 45, 500, 230);
            txtLog.Multiline = true;
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;

            AddLabel("Поточний стан маршруту:", 320, 290);
            txtRoute.SetBounds(320, 315, 500, 160);
            txtRoute.Multiline = true;
            txtRoute.ReadOnly = true;
            txtRoute.Font = new Font("Consolas", 10);

            AddLabel("Маршрути і копії (Prototype):", 840, 20);
            lbRoutes.SetBounds(840, 45, 330, 200);
            lbRoutes.SelectedIndexChanged += LbRoutes_SelectedIndexChanged;

            btnClone.SetBounds(840, 252, 330, 36);
            btnClone.Text = "Зробити копію вибраного";
            btnClone.Click += BtnClone_Click;

            txtStop.SetBounds(840, 298, 190, 28);
            txtStop.PlaceholderText = "нова зупинка";
            btnAddStop.SetBounds(1036, 296, 134, 32);
            btnAddStop.Text = "Додати";
            btnAddStop.Click += BtnAddStop_Click;

            AddLabel("Вибраний маршрут:", 840, 340);
            txtSelected.SetBounds(840, 365, 330, 240);
            txtSelected.Multiline = true;
            txtSelected.ReadOnly = true;
            txtSelected.Font = new Font("Consolas", 10);

            AddLabel("Спочатку побудуйте маршрут, потім вибирайте його у списку справа і робіть скільки завгодно копій.", 20, 495);

            Controls.AddRange(new Control[] { cbFrom, cbTo, cbPriority, btnStep, btnAll, btnReset, lbSteps,
                txtLog, txtRoute, lbRoutes, btnClone, txtStop, btnAddStop, txtSelected });
            txtRoute.Text = new Route().Show();
        }

        void AddLabel(string text, int x, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.Location = new Point(x, y);
            Controls.Add(l);
        }

        bool StartBuild()
        {
            if (cbFrom.Text == cbTo.Text)
            {
                MessageBox.Show("Місто відправлення і прибуття мають бути різними!");
                return false;
            }

            if (cbPriority.SelectedIndex == 0)
                builder = new FastRouteBuilder();
            else if (cbPriority.SelectedIndex == 1)
                builder = new GoodRoadRouteBuilder();
            else
                builder = new ShortRouteBuilder();

            director.SetBuilder(builder);
            txtLog.Clear();
            AddLog("Обрано будівельника: " + builder.GetType().Name);

            cbFrom.Enabled = false;
            cbTo.Enabled = false;
            cbPriority.Enabled = false;
            return true;
        }

        void BtnStep_Click(object sender, EventArgs e)
        {
            if (builder == null && !StartBuild())
                return;

            director.DoStep(currentStep, cbFrom.Text, cbTo.Text);
            AddLog("Крок " + (currentStep + 1) + ": " + builder.GetType().Name + "." + RouteDirector.StepNames[currentStep]);

            lbSteps.SelectedIndex = currentStep;
            txtRoute.Text = builder.GetResult().Show();
            currentStep++;

            if (currentStep == RouteDirector.StepNames.Length)
                Finish();
        }

        void BtnAll_Click(object sender, EventArgs e)
        {
            if (builder == null && !StartBuild())
                return;

            while (currentStep < RouteDirector.StepNames.Length)
                BtnStep_Click(sender, e);
        }

        void Finish()
        {
            AddLog("GetResult() - маршрут готовий!");
            btnStep.Enabled = false;
            btnAll.Enabled = false;

            Route r = builder.GetResult();
            routeCounter++;
            AddRoute(r, "Маршрут " + routeCounter, r.from + " - " + r.to + ", " + r.priority);
        }

        void BtnReset_Click(object sender, EventArgs e)
        {
            currentStep = 0;
            builder = null;
            txtLog.Clear();
            txtRoute.Text = new Route().Show();
            lbSteps.ClearSelected();
            cbFrom.Enabled = true;
            cbTo.Enabled = true;
            cbPriority.Enabled = true;
            btnStep.Enabled = true;
            btnAll.Enabled = true;
        }

        void AddLog(string text)
        {
            txtLog.AppendText(text + Environment.NewLine);
        }

        void AddRoute(Route r, string name, string info)
        {
            routes.Add(r);
            names.Add(name);
            lbRoutes.Items.Add(name + " (" + info + ")");
            lbRoutes.SelectedIndex = lbRoutes.Items.Count - 1;
        }

        void BtnClone_Click(object sender, EventArgs e)
        {
            int i = lbRoutes.SelectedIndex;
            if (i < 0)
            {
                MessageBox.Show("Спочатку побудуйте маршрут і виберіть його у списку.");
                return;
            }

            Route copy = routes[i].Clone();
            copyCounter++;
            AddRoute(copy, "Копія " + copyCounter, "з " + names[i]);
        }

        void BtnAddStop_Click(object sender, EventArgs e)
        {
            int i = lbRoutes.SelectedIndex;
            if (i < 0 || txtStop.Text.Trim() == "")
                return;

            routes[i].AddStop(txtStop.Text.Trim());
            txtStop.Clear();
            txtSelected.Text = routes[i].Show();
        }

        void LbRoutes_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = lbRoutes.SelectedIndex;
            if (i >= 0)
                txtSelected.Text = routes[i].Show();
        }
    }
}
