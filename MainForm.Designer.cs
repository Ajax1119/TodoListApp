namespace TodoListApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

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
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.flowTasksPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnAdd);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(640, 60);
            this.panelTop.TabIndex = 1;
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnAdd.Location = new System.Drawing.Point(230, 12);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(180, 36);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "+ Новая задача";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // flowTasksPanel
            // 
            this.flowTasksPanel.AutoScroll = true;
            this.flowTasksPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowTasksPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowTasksPanel.Location = new System.Drawing.Point(0, 60);
            this.flowTasksPanel.Name = "flowTasksPanel";
            this.flowTasksPanel.Size = new System.Drawing.Size(640, 420);
            this.flowTasksPanel.TabIndex = 0;
            this.flowTasksPanel.WrapContents = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 480);
            this.Controls.Add(this.flowTasksPanel);
            this.Controls.Add(this.panelTop);
            this.MinimumSize = new System.Drawing.Size(520, 300);
            this.Name = "MainForm";
            this.Text = "ToDoList";
            this.panelTop.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.FlowLayoutPanel flowTasksPanel;
    }
}