using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace BlueprintApp
{
    public class BlueprintForm : Form
    {
        private TextBox txtItemName;
        private Button btnSearch;
        private Button btnExpandAll;
        private Button btnCollapseAll;
        private ComboBox cmbConstructionSpeed;
        private Button btnCopyList;
        private Label lblConstructionSpeed;
        private Label lblTotalTime;
        private Panel topPanel;
        private SplitContainer splitContainer;
        private TreeView tvRequirements;
        private DataGridView dgvShoppingList;
        private bool _dataLoaded;

        private BuildRequirement _currentReqTree;
        private ContextMenuStrip tvContextMenu;


        public BlueprintForm()
        {
            Text = "Blueprint Requirements";
            Width = 900;
            Height = 600;
            BackColor = Color.FromArgb(30, 30, 30);
            ForeColor = Color.White;
            InitializeComponent();
        }

        private void InitializeComponent()
        {

            // Split container
            splitContainer = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterDistance = 300, BackColor = Color.FromArgb(30, 30, 30) };
            Controls.Add(splitContainer);
            // Top panel
            topPanel = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(5), BackColor = Color.FromArgb(45, 45, 45) };
            Controls.Add(topPanel);

            // Item input
            txtItemName = new TextBox { Location = new Point(10, 12), Width = 200, BackColor = Color.FromArgb(50, 50, 50), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            txtItemName.PlaceholderText = "Enter item to build...";
            topPanel.Controls.Add(txtItemName);

            // Search
            btnSearch = new Button { Text = "Search", Location = new Point(220, 10), Size = new Size(75, 28), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(70, 70, 70), ForeColor = Color.White };
            btnSearch.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 100);
            btnSearch.Click += BtnSearch_Click;
            topPanel.Controls.Add(btnSearch);

            // Expand All
            btnExpandAll = new Button { Text = "Expand All", Location = new Point(305, 10), Size = new Size(85, 28), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(70, 70, 70), ForeColor = Color.White };
            btnExpandAll.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 100);
            btnExpandAll.Click += (s, e) => tvRequirements.ExpandAll();
            topPanel.Controls.Add(btnExpandAll);

            // Collapse All
            btnCollapseAll = new Button { Text = "Collapse All", Location = new Point(395, 10), Size = new Size(90, 28), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(70, 70, 70), ForeColor = Color.White };
            btnCollapseAll.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 100);
            btnCollapseAll.Click += (s, e) => tvRequirements.CollapseAll();
            topPanel.Controls.Add(btnCollapseAll);

            // Construction Speed label
            lblConstructionSpeed = new Label { Text = "Construction Speed:", Location = new Point(500, 14), AutoSize = true, ForeColor = Color.White, BackColor = Color.Transparent };
            topPanel.Controls.Add(lblConstructionSpeed);

            // Construction Speed dropdown
            cmbConstructionSpeed = new ComboBox { Location = new Point(620, 12), Width = 80, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(50, 50, 50), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            cmbConstructionSpeed.Items.AddRange(new object[] { "100%", "122%", "166%", "196%" });
            cmbConstructionSpeed.SelectedIndex = 0;
            topPanel.Controls.Add(cmbConstructionSpeed);

            // Copy List button
            btnCopyList = new Button { Text = "Copy List", Location = new Point(710, 10), Size = new Size(80, 28), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(70, 70, 70), ForeColor = Color.White };
            btnCopyList.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 100);
            btnCopyList.Click += BtnCopyList_Click;
            topPanel.Controls.Add(btnCopyList);

            // Total time label
            lblTotalTime = new Label { Text = "Total Build Time: 0d 0h 0m 0s", Location = new Point(800, 14), AutoSize = true, ForeColor = Color.White, BackColor = Color.Transparent };
            topPanel.Controls.Add(lblTotalTime);



            // TreeView
            tvRequirements = new TreeView { Dock = DockStyle.Fill, HideSelection = false, BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White, BorderStyle = BorderStyle.None };
            splitContainer.Panel1.BackColor = Color.FromArgb(30, 30, 30);
            splitContainer.Panel1.Controls.Add(tvRequirements);

            // DataGridView
            dgvShoppingList = new DataGridView { Dock = DockStyle.Fill, ReadOnly = false, AllowUserToAddRows = false, AutoGenerateColumns = false, BackgroundColor = Color.FromArgb(40, 40, 40), BorderStyle = BorderStyle.None, GridColor = Color.FromArgb(60, 60, 60), ForeColor = Color.White };
            dgvShoppingList.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 60);
            dgvShoppingList.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvShoppingList.EnableHeadersVisualStyles = false;
            dgvShoppingList.RowHeadersVisible = false;

            // Done checkbox
            var colDone = new DataGridViewCheckBoxColumn { Name = "Done", HeaderText = "Done", Width = 50, FlatStyle = FlatStyle.Flat, ValueType = typeof(bool), DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(50, 50, 50), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(70, 70, 70), SelectionForeColor = Color.White } };
            dgvShoppingList.Columns.Add(colDone);
            // Material
            var colMat = new DataGridViewTextBoxColumn { DataPropertyName = "Key", HeaderText = "Material", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, Name = "Material", DefaultCellStyle = { BackColor = Color.FromArgb(50, 50, 50), ForeColor = Color.White } };
            dgvShoppingList.Columns.Add(colMat);
            // Quantity
            var colQty = new DataGridViewTextBoxColumn { DataPropertyName = "Value", HeaderText = "Qty", Width = 100, Name = "Qty", DefaultCellStyle = { Format = "N0", BackColor = Color.FromArgb(50, 50, 50), ForeColor = Color.White } };
            dgvShoppingList.Columns.Add(colQty);
            splitContainer.Panel2.BackColor = Color.FromArgb(30, 30, 30);
            splitContainer.Panel2.Controls.Add(dgvShoppingList);

            // Data error / edits
            dgvShoppingList.DataError += (s, e) => e.ThrowException = false;
            dgvShoppingList.CurrentCellDirtyStateChanged += DgvShoppingList_CurrentCellDirtyStateChanged;
            dgvShoppingList.CellValueChanged += DgvShoppingList_CellValueChanged;

            // 1) Create & hook up the context menu
            tvContextMenu = new ContextMenuStrip();
            tvContextMenu.Items.Add("Remove Requirement", null, RemoveNode_Click);
            tvRequirements.ContextMenuStrip = tvContextMenu;

            // 2) Make right-click also select the node
            tvRequirements.NodeMouseClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                {
                    tvRequirements.SelectedNode = tvRequirements.GetNodeAt(e.Location);
                }
            };
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            var itemName = txtItemName.Text.Trim();
            if (string.IsNullOrEmpty(itemName))
            {
                MessageBox.Show("Please enter an item name.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!_dataLoaded)
            {
                BlueprintRequirementHelper.LoadAllItemsFile(Path.Combine(Application.StartupPath, "AllItems.txt"));
                _dataLoaded = true;
            }
            var reqTree = BlueprintRequirementHelper.GetFullBuildRequirements(itemName);

            // Tree
            tvRequirements.BeginUpdate(); tvRequirements.Nodes.Clear();
            tvRequirements.Nodes.Add(BuildNode(reqTree)); tvRequirements.ExpandAll(); tvRequirements.EndUpdate();

            // Grid
            var flat = BlueprintRequirementHelper.FlattenRequirements(reqTree).OrderBy(kv => kv.Key).ToList();
            dgvShoppingList.DataSource = flat;
            foreach (DataGridViewRow row in dgvShoppingList.Rows) row.Cells["Done"].Value = false;

            // Total time
            var total = ComputeCriticalPathTime(reqTree);
            lblTotalTime.Text = $"Total Build Time: {total.Days}d {total.Hours}h {total.Minutes}m {total.Seconds}s";


            _currentReqTree = BlueprintRequirementHelper.GetFullBuildRequirements(itemName);
            RefreshTreeAndList();
        }

        private void RefreshTreeAndList()
        {
            // rebuild TreeView
            tvRequirements.BeginUpdate();
            tvRequirements.Nodes.Clear();
            tvRequirements.Nodes.Add(BuildNode(_currentReqTree));
            tvRequirements.ExpandAll();
            tvRequirements.EndUpdate();

            // rebuild grid
            var flat = BlueprintRequirementHelper
                           .FlattenRequirements(_currentReqTree)
                           .OrderBy(kv => kv.Key)
                           .ToList();
            dgvShoppingList.DataSource = flat;
            foreach (DataGridViewRow row in dgvShoppingList.Rows)
                row.Cells["Done"].Value = false;

            // recalc total time
            var total = ComputeCriticalPathTime(_currentReqTree);
            lblTotalTime.Text = $"Total Build Time: {total.Days}d {total.Hours}h {total.Minutes}m {total.Seconds}s";
        }

        private void BtnCopyList_Click(object sender, EventArgs e)
        {
            var sb = new StringBuilder();
            foreach (DataGridViewRow row in dgvShoppingList.Rows)
            {
                var mat = row.Cells["Material"].Value;
                var qty = row.Cells["Qty"].Value;
                sb.AppendLine($"{mat}\t{qty}");
            }
            Clipboard.SetText(sb.ToString());
        }

        private void RemoveNode_Click(object sender, EventArgs e)
        {
            var node = tvRequirements.SelectedNode;
            if (node == null || _currentReqTree == null) return;

            // the node.Text is like "ItemName (x123)"; strip off the quantity:
            var itemName = node.Text.Split(new[] { " (x" }, StringSplitOptions.None)[0];

            if (RemoveRequirement(_currentReqTree, itemName))
                RefreshTreeAndList();
        }

        private bool RemoveRequirement(BuildRequirement parent, string name)
        {
            for (int i = 0; i < parent.SubRequirements.Count; i++)
            {
                var child = parent.SubRequirements[i];
                if (string.Equals(child.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    parent.SubRequirements.RemoveAt(i);
                    return true;
                }
                if (RemoveRequirement(child, name))
                    return true;
            }
            return false;
        }

        private void DgvShoppingList_CurrentCellDirtyStateChanged(object s, EventArgs e)
        {
            if (dgvShoppingList.IsCurrentCellDirty)
                dgvShoppingList.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
        private void DgvShoppingList_CellValueChanged(object s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvShoppingList.Columns[e.ColumnIndex].Name != "Done") return;
            var row = dgvShoppingList.Rows[e.RowIndex];
            var done = Convert.ToBoolean(row.Cells["Done"].Value);
            row.DefaultCellStyle.BackColor = done ? Color.FromArgb(0, 100, 0) : Color.FromArgb(50, 50, 50);
            row.DefaultCellStyle.ForeColor = Color.White;
        }

        /// <summary>
        /// Returns the total build‐time along the longest branch (critical path).
        /// </summary>
        private TimeSpan ComputeCriticalPathTime(BuildRequirement root)
        {
            if (root == null) return TimeSpan.Zero;

            // 1) parse speed multiplier (e.g. "122%" → 2.22)
            var s = (cmbConstructionSpeed.SelectedItem as string)?.TrimEnd('%');
            double perc = 100;
            double.TryParse(s, out perc);
            double mult = perc / 100.0 + 1.0;

            // 2) recursively compute seconds
            var totalSeconds = ComputePathSeconds(root, mult);
            return TimeSpan.FromSeconds(totalSeconds);
        }

        /// <summary>
        /// Recursively computes ownTime + max(childTime) for every node.
        /// </summary>
        private double ComputePathSeconds(BuildRequirement node, double multiplier)
        {
            // 1) this node’s own build time
            double ownSecs = 0;
            if (node.Manhours.HasValue && node.Workforce.HasValue)
            {
                ownSecs = node.Manhours.Value
                         * 10.0
                         / (multiplier * node.Workforce.Value);
            }

            // 2) find the slowest child path
            double maxChildSecs = 0;
            foreach (var child in node.SubRequirements)
            {
                var childPath = ComputePathSeconds(child, multiplier);
                if (childPath > maxChildSecs)
                    maxChildSecs = childPath;
            }

            // 3) critical path = own + slowest child branch
            return ownSecs + maxChildSecs;
        }

        private TreeNode BuildNode(BuildRequirement req)
        {
            var sb = new StringBuilder($"{req.Name} (x{req.Amount:N0})");
            if (req.Manhours.HasValue)
            {
                sb.Append($"  Manhours {req.Manhours.Value:N0} | Workforce: ");
                sb.Append(req.Workforce.HasValue ? req.Workforce.Value.ToString("N0") : "∞");
                // build time
                if (req.Workforce.HasValue)
                {
                    var s = (cmbConstructionSpeed.SelectedItem as string)?.TrimEnd('%'); double perc = 100; double.TryParse(s, out perc);
                    double mult = perc / 100.0 + 1.0;
                    double secs = req.Manhours.Value * 10.0 / (mult * req.Workforce.Value);
                    var ts = TimeSpan.FromSeconds(secs);
                    sb.Append($" | Build Time: {ts.Days}d {ts.Hours}h {ts.Minutes}m {ts.Seconds}s");
                }
            }
            var node = new TreeNode(sb.ToString()) { BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White };
            foreach (var sub in req.SubRequirements) node.Nodes.Add(BuildNode(sub));
            return node;
        }
    }
}