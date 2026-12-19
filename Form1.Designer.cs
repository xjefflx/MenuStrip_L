namespace MenuStrip
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            nuevoToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            verToolStripMenuItem = new ToolStripMenuItem();
            cerrarToolStripMenuItem = new ToolStripMenuItem();
            txtEditor = new TextBox();
            toolStrip1 = new ToolStrip();
            tsbLimpiar = new ToolStripButton();
            tsbRojo = new ToolStripButton();
            contextMenuStrip1 = new ContextMenuStrip(components);
            txtE = new TextBox();
            btnGuardar = new Button();
            btnLimpiar = new Button();
            textBox2 = new TextBox();
            BottomToolStripPanel = new ToolStripPanel();
            miniToolStrip = new StatusStrip();
            pbrGuardado = new ToolStripProgressBar();
            lblEstadoEdicion = new ToolStripStatusLabel();
            lblCursosr = new ToolStripStatusLabel();
            lblHoraSistema = new ToolStripStatusLabel();
            TopToolStripPanel = new ToolStripPanel();
            RightToolStripPanel = new ToolStripPanel();
            LeftToolStripPanel = new ToolStripPanel();
            ContentPanel = new ToolStripContentPanel();
            statusStrip1 = new StatusStrip();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { nuevoToolStripMenuItem, salirToolStripMenuItem, verToolStripMenuItem, cerrarToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 3, 0, 3);
            menuStrip1.Size = new Size(914, 30);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // nuevoToolStripMenuItem
            // 
            nuevoToolStripMenuItem.Name = "nuevoToolStripMenuItem";
            nuevoToolStripMenuItem.Size = new Size(66, 24);
            nuevoToolStripMenuItem.Text = "Nuevo";
            nuevoToolStripMenuItem.Click += nuevoToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(52, 24);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click_1;
            // 
            // verToolStripMenuItem
            // 
            verToolStripMenuItem.Name = "verToolStripMenuItem";
            verToolStripMenuItem.Size = new Size(44, 24);
            verToolStripMenuItem.Text = "Ver";
            verToolStripMenuItem.Click += verToolStripMenuItem_Click;
            // 
            // cerrarToolStripMenuItem
            // 
            cerrarToolStripMenuItem.Name = "cerrarToolStripMenuItem";
            cerrarToolStripMenuItem.Size = new Size(63, 24);
            cerrarToolStripMenuItem.Text = "Cerrar";
            cerrarToolStripMenuItem.Click += cerrarToolStripMenuItem_Click;
            // 
            // txtEditor
            // 
            txtEditor.Location = new Point(178, 291);
            txtEditor.Margin = new Padding(3, 4, 3, 4);
            txtEditor.Name = "txtEditor";
            txtEditor.Size = new Size(114, 27);
            txtEditor.TabIndex = 1;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbLimpiar, tsbRojo });
            toolStrip1.Location = new Point(0, 30);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(914, 27);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsbLimpiar
            // 
            tsbLimpiar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbLimpiar.Image = (Image)resources.GetObject("tsbLimpiar.Image");
            tsbLimpiar.ImageTransparentColor = Color.Magenta;
            tsbLimpiar.Name = "tsbLimpiar";
            tsbLimpiar.Overflow = ToolStripItemOverflow.Never;
            tsbLimpiar.Size = new Size(63, 24);
            tsbLimpiar.Text = "Limpiar";
            tsbLimpiar.Click += tsbLimpiar_Click;
            // 
            // tsbRojo
            // 
            tsbRojo.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbRojo.Image = (Image)resources.GetObject("tsbRojo.Image");
            tsbRojo.ImageTransparentColor = Color.Magenta;
            tsbRojo.Name = "tsbRojo";
            tsbRojo.Size = new Size(84, 24);
            tsbRojo.Text = "Color Rojo";
            tsbRojo.Click += tsbRojo_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // txtE
            // 
            txtE.Dock = DockStyle.Top;
            txtE.Location = new Point(0, 57);
            txtE.Margin = new Padding(3, 4, 3, 4);
            txtE.Multiline = true;
            txtE.Name = "txtE";
            txtE.Size = new Size(914, 216);
            txtE.TabIndex = 4;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(118, 420);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(86, 31);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(218, 420);
            btnLimpiar.Margin = new Padding(3, 4, 3, 4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(86, 31);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(152, 381);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(114, 27);
            textBox2.TabIndex = 10;
            textBox2.Text = ". . .";
            // 
            // BottomToolStripPanel
            // 
            BottomToolStripPanel.Location = new Point(0, 0);
            BottomToolStripPanel.Name = "BottomToolStripPanel";
            BottomToolStripPanel.Orientation = Orientation.Horizontal;
            BottomToolStripPanel.RowMargin = new Padding(3, 0, 0, 0);
            BottomToolStripPanel.Size = new Size(0, 0);
            // 
            // miniToolStrip
            // 
            miniToolStrip.AccessibleName = "Selección de nuevo elemento";
            miniToolStrip.AccessibleRole = AccessibleRole.ButtonDropDown;
            miniToolStrip.AutoSize = false;
            miniToolStrip.Dock = DockStyle.None;
            miniToolStrip.ImageScalingSize = new Size(20, 20);
            miniToolStrip.Location = new Point(152, 24);
            miniToolStrip.Name = "miniToolStrip";
            miniToolStrip.Size = new Size(150, 22);
            miniToolStrip.TabIndex = 7;
            // 
            // pbrGuardado
            // 
            pbrGuardado.Name = "pbrGuardado";
            pbrGuardado.Size = new Size(114, 22);
            // 
            // lblEstadoEdicion
            // 
            lblEstadoEdicion.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblEstadoEdicion.Name = "lblEstadoEdicion";
            lblEstadoEdicion.Size = new Size(369, 24);
            lblEstadoEdicion.Spring = true;
            lblEstadoEdicion.Text = "Sin Cambios";
            // 
            // lblCursosr
            // 
            lblCursosr.Name = "lblCursosr";
            lblCursosr.Size = new Size(42, 24);
            lblCursosr.Text = "Pos:0";
            // 
            // lblHoraSistema
            // 
            lblHoraSistema.Name = "lblHoraSistema";
            lblHoraSistema.Size = new Size(369, 24);
            lblHoraSistema.Spring = true;
            lblHoraSistema.Text = "--.--.--";
            lblHoraSistema.TextDirection = ToolStripTextDirection.Horizontal;
            // 
            // TopToolStripPanel
            // 
            TopToolStripPanel.Location = new Point(0, 0);
            TopToolStripPanel.Name = "TopToolStripPanel";
            TopToolStripPanel.Orientation = Orientation.Horizontal;
            TopToolStripPanel.RowMargin = new Padding(3, 0, 0, 0);
            TopToolStripPanel.Size = new Size(0, 0);
            // 
            // RightToolStripPanel
            // 
            RightToolStripPanel.Location = new Point(0, 0);
            RightToolStripPanel.Name = "RightToolStripPanel";
            RightToolStripPanel.Orientation = Orientation.Horizontal;
            RightToolStripPanel.RowMargin = new Padding(3, 0, 0, 0);
            RightToolStripPanel.Size = new Size(0, 0);
            // 
            // LeftToolStripPanel
            // 
            LeftToolStripPanel.Location = new Point(0, 0);
            LeftToolStripPanel.Name = "LeftToolStripPanel";
            LeftToolStripPanel.Orientation = Orientation.Horizontal;
            LeftToolStripPanel.RowMargin = new Padding(3, 0, 0, 0);
            LeftToolStripPanel.Size = new Size(0, 0);
            // 
            // ContentPanel
            // 
            ContentPanel.Size = new Size(150, 128);
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblEstadoEdicion, lblCursosr, lblHoraSistema, pbrGuardado });
            statusStrip1.Location = new Point(0, 570);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 16, 0);
            statusStrip1.Size = new Size(914, 30);
            statusStrip1.TabIndex = 7;
            statusStrip1.Text = "statusStrip1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(textBox2);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(statusStrip1);
            Controls.Add(txtE);
            Controls.Add(toolStrip1);
            Controls.Add(txtEditor);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private TextBox txtEditor;
        private ToolStripMenuItem nuevoToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem verToolStripMenuItem;
        private ToolStripMenuItem cerrarToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton tsbLimpiar;
        private ToolStripButton tsbRojo;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtE;
        private ToolStripContainer toolStripContainer1;
        private Button btnGuardar;
        private Button btnLimpiar;
        private TextBox textBox2;
        private ToolStripPanel BottomToolStripPanel;
        private StatusStrip miniToolStrip;
        private ToolStripProgressBar pbrGuardado;
        private ToolStripStatusLabel lblEstadoEdicion;
        private ToolStripStatusLabel lblCursosr;
        private ToolStripStatusLabel lblHoraSistema;
        private ToolStripPanel TopToolStripPanel;
        private ToolStripPanel RightToolStripPanel;
        private ToolStripPanel LeftToolStripPanel;
        private ToolStripContentPanel ContentPanel;
        private StatusStrip statusStrip1;
    }
}
