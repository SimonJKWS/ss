namespace ssbot_6_cs
{
    partial class CommandPanelForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Panel for dynamic F1–F12 command buttons.
        private System.Windows.Forms.Panel pnlDynamicCommands;      
        private System.Windows.Forms.Button btnToggleFCAmplifier;
        private System.Windows.Forms.Button btnLayDrones;
        private System.Windows.Forms.Button btnScoopOwnedDrones;
        private System.Windows.Forms.Button btnEnableTravelAura;
        private System.Windows.Forms.Button btnCombatAuras;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlDynamicCommands = new System.Windows.Forms.Panel();
            this.btnToggleFCAmplifier = new System.Windows.Forms.Button();
            this.btnLayDrones = new System.Windows.Forms.Button();
            this.btnScoopOwnedDrones = new System.Windows.Forms.Button();
            this.btnEnableTravelAura = new System.Windows.Forms.Button();
            this.btnCombatAuras = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // pnlDynamicCommands
            // 
            this.pnlDynamicCommands.Location = new System.Drawing.Point(10, 10);
            this.pnlDynamicCommands.Name = "pnlDynamicCommands";
            this.pnlDynamicCommands.Size = new System.Drawing.Size(260, 500);
            this.pnlDynamicCommands.TabIndex = 0;
            // 
            // btnToggleFCAmplifier
            // 
            this.btnToggleFCAmplifier.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnToggleFCAmplifier.Location = new System.Drawing.Point(300, 10); // Moved to right
            this.btnToggleFCAmplifier.Name = "btnToggleFCAmplifier";
            this.btnToggleFCAmplifier.Size = new System.Drawing.Size(150, 30);
            this.btnToggleFCAmplifier.TabIndex = 1;
            this.btnToggleFCAmplifier.Text = "FC Amplifier: OFF";
            this.btnToggleFCAmplifier.UseVisualStyleBackColor = true;
            this.btnToggleFCAmplifier.Click += new System.EventHandler(this.btnToggleFCAmplifier_Click);
            // 
            // btnLayDrones
            // 
            this.btnLayDrones.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnLayDrones.Location = new System.Drawing.Point(300, 50); // Adjust Y as needed
            this.btnLayDrones.Name = "btnLayDrones";
            this.btnLayDrones.Size = new System.Drawing.Size(150, 30);
            this.btnLayDrones.TabIndex = 2;
            this.btnLayDrones.Text = "Lay Drones";
            this.btnLayDrones.UseVisualStyleBackColor = true;
            this.btnLayDrones.Click += new System.EventHandler(this.btnLayDrones_Click);
            // 
            // btnScoopOwnedDrones
            // 
            this.btnScoopOwnedDrones.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnScoopOwnedDrones.Location = new System.Drawing.Point(300, 90); // Adjust Y as needed
            this.btnScoopOwnedDrones.Name = "btnScoopOwnedDrones";
            this.btnScoopOwnedDrones.Size = new System.Drawing.Size(150, 30);
            this.btnScoopOwnedDrones.TabIndex = 3;
            this.btnScoopOwnedDrones.Text = "Scoop Owned Drones";
            this.btnScoopOwnedDrones.UseVisualStyleBackColor = true;
            this.btnScoopOwnedDrones.Click += new System.EventHandler(this.btnScoopOwnedDrones_Click);
            // 
            // btnEnableTravelAura
            // 
            this.btnEnableTravelAura.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnEnableTravelAura.Location = new System.Drawing.Point(300, 130); // Adjust Y as needed
            this.btnEnableTravelAura.Name = "btnEnableTravelAura";
            this.btnEnableTravelAura.Size = new System.Drawing.Size(150, 30);
            this.btnEnableTravelAura.TabIndex = 4;
            this.btnEnableTravelAura.Text = "Enable Travel Aura";
            this.btnEnableTravelAura.UseVisualStyleBackColor = true;
            this.btnEnableTravelAura.Click += new System.EventHandler(this.btnEnableTravelAura_Click);
            // 
            // btnCombatAuras
            // 
            this.btnCombatAuras.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnCombatAuras.Location = new System.Drawing.Point(300, 170); // Adjust Y as needed
            this.btnCombatAuras.Name = "btnCombatAuras";
            this.btnCombatAuras.Size = new System.Drawing.Size(150, 30);
            this.btnCombatAuras.TabIndex = 5;
            this.btnCombatAuras.Text = "Combat Auras";
            this.btnCombatAuras.UseVisualStyleBackColor = true;
            this.btnCombatAuras.Click += new System.EventHandler(this.btnCombatAuras_Click);
            // 
            // CommandPanelForm
            // 
            this.ClientSize = new System.Drawing.Size(470, 530); // Adjust width as needed.
            this.Controls.Add(this.btnCombatAuras);
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.Controls.Add(this.btnEnableTravelAura);
            this.Controls.Add(this.btnScoopOwnedDrones);
            this.Controls.Add(this.btnLayDrones);
            this.Controls.Add(this.btnToggleFCAmplifier);
            this.Controls.Add(this.pnlDynamicCommands);
            this.Name = "CommandPanelForm";
            this.Text = "Command Panel";
            this.ResumeLayout(false);
        }

        #endregion
    }
}
