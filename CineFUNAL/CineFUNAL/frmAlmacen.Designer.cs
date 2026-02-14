namespace CineFUNAL
{
    partial class frmAlmacen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAlmacen));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gboxProductos = new System.Windows.Forms.GroupBox();
            this.btnSalirGeneral = new System.Windows.Forms.Button();
            this.gboxSede = new System.Windows.Forms.GroupBox();
            this.lblCine = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.comboBox3 = new System.Windows.Forms.ComboBox();
            this.comboBox4 = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.txtIGV = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtPrecioNeto = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.cboxCodigo = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblProducto = new System.Windows.Forms.Label();
            this.cboxProducto = new System.Windows.Forms.ComboBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cboxPromocion = new System.Windows.Forms.ComboBox();
            this.txtCostoAgregado = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCostoPublic = new System.Windows.Forms.TextBox();
            this.txtCostoUnit = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnEditar = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.producto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.costoagregado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.costopublico = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnSalirAlmacen = new System.Windows.Forms.Button();
            this.gboxProductos.SuspendLayout();
            this.gboxSede.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // gboxProductos
            // 
            this.gboxProductos.BackColor = System.Drawing.Color.Transparent;
            this.gboxProductos.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("gboxProductos.BackgroundImage")));
            this.gboxProductos.Controls.Add(this.btnSalirGeneral);
            this.gboxProductos.Controls.Add(this.gboxSede);
            this.gboxProductos.Controls.Add(this.groupBox2);
            this.gboxProductos.Controls.Add(this.pictureBox2);
            this.gboxProductos.Controls.Add(this.btnEliminar);
            this.gboxProductos.Controls.Add(this.button1);
            this.gboxProductos.Controls.Add(this.groupBox1);
            this.gboxProductos.Controls.Add(this.btnEditar);
            this.gboxProductos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gboxProductos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.gboxProductos.Location = new System.Drawing.Point(16, 15);
            this.gboxProductos.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gboxProductos.Name = "gboxProductos";
            this.gboxProductos.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gboxProductos.Size = new System.Drawing.Size(1272, 501);
            this.gboxProductos.TabIndex = 36;
            this.gboxProductos.TabStop = false;
            // 
            // btnSalirGeneral
            // 
            this.btnSalirGeneral.Location = new System.Drawing.Point(1300, 0);
            this.btnSalirGeneral.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSalirGeneral.Name = "btnSalirGeneral";
            this.btnSalirGeneral.Size = new System.Drawing.Size(31, 27);
            this.btnSalirGeneral.TabIndex = 120;
            this.btnSalirGeneral.Text = "X";
            this.btnSalirGeneral.UseVisualStyleBackColor = true;
            this.btnSalirGeneral.Click += new System.EventHandler(this.btnSalirGeneral_Click);
            // 
            // gboxSede
            // 
            this.gboxSede.Controls.Add(this.lblCine);
            this.gboxSede.Controls.Add(this.label8);
            this.gboxSede.Controls.Add(this.comboBox3);
            this.gboxSede.Controls.Add(this.comboBox4);
            this.gboxSede.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.gboxSede.Location = new System.Drawing.Point(8, 31);
            this.gboxSede.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gboxSede.Name = "gboxSede";
            this.gboxSede.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gboxSede.Size = new System.Drawing.Size(896, 70);
            this.gboxSede.TabIndex = 75;
            this.gboxSede.TabStop = false;
            this.gboxSede.Text = "Sede";
            // 
            // lblCine
            // 
            this.lblCine.AutoSize = true;
            this.lblCine.BackColor = System.Drawing.Color.Transparent;
            this.lblCine.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.lblCine.Location = new System.Drawing.Point(528, 28);
            this.lblCine.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCine.Name = "lblCine";
            this.lblCine.Size = new System.Drawing.Size(53, 24);
            this.lblCine.TabIndex = 113;
            this.lblCine.Text = "Cine";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.label8.Location = new System.Drawing.Point(25, 23);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(76, 24);
            this.label8.TabIndex = 112;
            this.label8.Text = "Ciudad";
            // 
            // comboBox3
            // 
            this.comboBox3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.comboBox3.FormattingEnabled = true;
            this.comboBox3.Items.AddRange(new object[] {
            "AREQUIPA",
            "LIMA",
            "TRUJILLO"});
            this.comboBox3.Location = new System.Drawing.Point(129, 25);
            this.comboBox3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBox3.Name = "comboBox3";
            this.comboBox3.Size = new System.Drawing.Size(181, 33);
            this.comboBox3.TabIndex = 13;
            this.comboBox3.SelectedIndexChanged += new System.EventHandler(this.comboBox3_SelectedIndexChanged_1);
            // 
            // comboBox4
            // 
            this.comboBox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.comboBox4.Enabled = false;
            this.comboBox4.FormattingEnabled = true;
            this.comboBox4.Location = new System.Drawing.Point(613, 23);
            this.comboBox4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBox4.Name = "comboBox4";
            this.comboBox4.Size = new System.Drawing.Size(180, 33);
            this.comboBox4.TabIndex = 14;
            this.comboBox4.SelectedIndexChanged += new System.EventHandler(this.comboBox4_SelectedIndexChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblCantidad);
            this.groupBox2.Controls.Add(this.txtCantidad);
            this.groupBox2.Controls.Add(this.txtTotal);
            this.groupBox2.Controls.Add(this.txtIGV);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.txtPrecioNeto);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.cboxCodigo);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.lblProducto);
            this.groupBox2.Controls.Add(this.cboxProducto);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.White;
            this.groupBox2.Location = new System.Drawing.Point(8, 108);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Size = new System.Drawing.Size(427, 358);
            this.groupBox2.TabIndex = 76;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "REGISTRO";
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.lblCantidad.Location = new System.Drawing.Point(25, 129);
            this.lblCantidad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(99, 25);
            this.lblCantidad.TabIndex = 122;
            this.lblCantidad.Text = "Cantidad";
            // 
            // txtCantidad
            // 
            this.txtCantidad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.txtCantidad.Enabled = false;
            this.txtCantidad.ForeColor = System.Drawing.Color.Snow;
            this.txtCantidad.Location = new System.Drawing.Point(168, 126);
            this.txtCantidad.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(223, 30);
            this.txtCantidad.TabIndex = 121;
            this.txtCantidad.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCantidad_KeyPress);
            // 
            // txtTotal
            // 
            this.txtTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.txtTotal.Enabled = false;
            this.txtTotal.ForeColor = System.Drawing.Color.Snow;
            this.txtTotal.Location = new System.Drawing.Point(168, 265);
            this.txtTotal.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Size = new System.Drawing.Size(223, 30);
            this.txtTotal.TabIndex = 74;
            // 
            // txtIGV
            // 
            this.txtIGV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.txtIGV.Enabled = false;
            this.txtIGV.ForeColor = System.Drawing.Color.Snow;
            this.txtIGV.Location = new System.Drawing.Point(168, 220);
            this.txtIGV.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtIGV.Name = "txtIGV";
            this.txtIGV.Size = new System.Drawing.Size(223, 30);
            this.txtIGV.TabIndex = 47;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.label14.Location = new System.Drawing.Point(60, 228);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(49, 25);
            this.label14.TabIndex = 46;
            this.label14.Text = "IGV";
            // 
            // txtPrecioNeto
            // 
            this.txtPrecioNeto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.txtPrecioNeto.Enabled = false;
            this.txtPrecioNeto.ForeColor = System.Drawing.Color.Snow;
            this.txtPrecioNeto.Location = new System.Drawing.Point(169, 174);
            this.txtPrecioNeto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPrecioNeto.Name = "txtPrecioNeto";
            this.txtPrecioNeto.Size = new System.Drawing.Size(223, 30);
            this.txtPrecioNeto.TabIndex = 44;
            this.txtPrecioNeto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.label1.Location = new System.Drawing.Point(60, 268);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 25);
            this.label1.TabIndex = 65;
            this.label1.Text = "Total";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.label13.Location = new System.Drawing.Point(25, 181);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(124, 25);
            this.label13.TabIndex = 43;
            this.label13.Text = "Precio Neto";
            // 
            // cboxCodigo
            // 
            this.cboxCodigo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.cboxCodigo.Enabled = false;
            this.cboxCodigo.ForeColor = System.Drawing.Color.Snow;
            this.cboxCodigo.FormattingEnabled = true;
            this.cboxCodigo.Items.AddRange(new object[] {
            "01 - GASEOSAS",
            "02 - CANCHITAS",
            "03 - DULCES"});
            this.cboxCodigo.Location = new System.Drawing.Point(168, 30);
            this.cboxCodigo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboxCodigo.Name = "cboxCodigo";
            this.cboxCodigo.Size = new System.Drawing.Size(223, 33);
            this.cboxCodigo.TabIndex = 42;
            this.cboxCodigo.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.label4.Location = new System.Drawing.Point(37, 33);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 25);
            this.label4.TabIndex = 41;
            this.label4.Text = "Codigo";
            // 
            // lblProducto
            // 
            this.lblProducto.AutoSize = true;
            this.lblProducto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.lblProducto.Location = new System.Drawing.Point(37, 80);
            this.lblProducto.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.Size = new System.Drawing.Size(98, 25);
            this.lblProducto.TabIndex = 21;
            this.lblProducto.Text = "Producto";
            // 
            // cboxProducto
            // 
            this.cboxProducto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.cboxProducto.Enabled = false;
            this.cboxProducto.ForeColor = System.Drawing.Color.Snow;
            this.cboxProducto.FormattingEnabled = true;
            this.cboxProducto.Items.AddRange(new object[] {
            "CANCHITA DULCE",
            "CANCHITA SALADA",
            "CANCHITA MIXTA",
            "NACHOS",
            "HOT DOG",
            "DULCES",
            "COLA DRIVE",
            "COLA DRIVE (SIN AZUCAR)",
            "ORANGE",
            "ORANGE (SIN AZUCAR)",
            "INKA PERU",
            "INKA PERU (SIN AZUCAR)"});
            this.cboxProducto.Location = new System.Drawing.Point(168, 76);
            this.cboxProducto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboxProducto.Name = "cboxProducto";
            this.cboxProducto.Size = new System.Drawing.Size(223, 33);
            this.cboxProducto.TabIndex = 25;
            this.cboxProducto.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(941, 54);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(264, 324);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 33;
            this.pictureBox2.TabStop = false;
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.btnEliminar.Enabled = false;
            this.btnEliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.Color.Black;
            this.btnEliminar.Location = new System.Drawing.Point(784, 364);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(149, 39);
            this.btnEliminar.TabIndex = 36;
            this.btnEliminar.Text = "ELIMINAR";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(443, 364);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(149, 36);
            this.button1.TabIndex = 33;
            this.button1.Text = "AGREGAR";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.cboxPromocion);
            this.groupBox1.Controls.Add(this.txtCostoAgregado);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtCostoPublic);
            this.groupBox1.Controls.Add(this.txtCostoUnit);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(476, 108);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(428, 236);
            this.groupBox1.TabIndex = 66;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "PRECIO";
            // 
            // cboxPromocion
            // 
            this.cboxPromocion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.cboxPromocion.FormattingEnabled = true;
            this.cboxPromocion.Items.AddRange(new object[] {
            "Habilitado",
            "No-Habilitado"});
            this.cboxPromocion.Location = new System.Drawing.Point(223, 138);
            this.cboxPromocion.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboxPromocion.Name = "cboxPromocion";
            this.cboxPromocion.Size = new System.Drawing.Size(173, 33);
            this.cboxPromocion.TabIndex = 115;
            this.cboxPromocion.SelectedIndexChanged += new System.EventHandler(this.cboPromocion_SelectedIndexChanged);
            // 
            // txtCostoAgregado
            // 
            this.txtCostoAgregado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.txtCostoAgregado.Enabled = false;
            this.txtCostoAgregado.ForeColor = System.Drawing.Color.Snow;
            this.txtCostoAgregado.Location = new System.Drawing.Point(223, 100);
            this.txtCostoAgregado.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCostoAgregado.Name = "txtCostoAgregado";
            this.txtCostoAgregado.Size = new System.Drawing.Size(173, 30);
            this.txtCostoAgregado.TabIndex = 81;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.label2.Location = new System.Drawing.Point(11, 103);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(169, 25);
            this.label2.TabIndex = 80;
            this.label2.Text = "Costo Agregado";
            // 
            // txtCostoPublic
            // 
            this.txtCostoPublic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.txtCostoPublic.Enabled = false;
            this.txtCostoPublic.ForeColor = System.Drawing.Color.Snow;
            this.txtCostoPublic.Location = new System.Drawing.Point(223, 186);
            this.txtCostoPublic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCostoPublic.Name = "txtCostoPublic";
            this.txtCostoPublic.Size = new System.Drawing.Size(173, 30);
            this.txtCostoPublic.TabIndex = 77;
            // 
            // txtCostoUnit
            // 
            this.txtCostoUnit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.txtCostoUnit.Enabled = false;
            this.txtCostoUnit.ForeColor = System.Drawing.Color.Snow;
            this.txtCostoUnit.Location = new System.Drawing.Point(223, 54);
            this.txtCostoUnit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCostoUnit.Name = "txtCostoUnit";
            this.txtCostoUnit.Size = new System.Drawing.Size(173, 30);
            this.txtCostoUnit.TabIndex = 75;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.label5.Location = new System.Drawing.Point(9, 193);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(146, 25);
            this.label5.TabIndex = 73;
            this.label5.Text = "Costo Publico";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.label3.Location = new System.Drawing.Point(13, 149);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(147, 25);
            this.label3.TabIndex = 72;
            this.label3.Text = "Dsc. Combos ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.label6.Location = new System.Drawing.Point(8, 52);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(149, 25);
            this.label6.TabIndex = 69;
            this.label6.Text = "Costo Unitario";
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.btnEditar.Enabled = false;
            this.btnEditar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditar.ForeColor = System.Drawing.Color.Black;
            this.btnEditar.Location = new System.Drawing.Point(617, 366);
            this.btnEditar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(143, 37);
            this.btnEditar.TabIndex = 34;
            this.btnEditar.Text = "EDITAR";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Snow;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Snow;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Snow;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.Snow;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.producto,
            this.Column3,
            this.Column5,
            this.costoagregado,
            this.costopublico});
            this.dataGridView1.GridColor = System.Drawing.Color.Black;
            this.dataGridView1.Location = new System.Drawing.Point(16, 523);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(1007, 170);
            this.dataGridView1.TabIndex = 37;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "CODIGO";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 125;
            // 
            // producto
            // 
            this.producto.HeaderText = "PRODUCTO";
            this.producto.MinimumWidth = 6;
            this.producto.Name = "producto";
            this.producto.ReadOnly = true;
            this.producto.Width = 125;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "PRECIO NETO ";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 125;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "PRECIO UNITARIO ";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 125;
            // 
            // costoagregado
            // 
            this.costoagregado.HeaderText = "COSTO AGREGADO";
            this.costoagregado.MinimumWidth = 6;
            this.costoagregado.Name = "costoagregado";
            this.costoagregado.ReadOnly = true;
            this.costoagregado.Width = 125;
            // 
            // costopublico
            // 
            this.costopublico.HeaderText = "COSTO PUBLICO";
            this.costopublico.MinimumWidth = 6;
            this.costopublico.Name = "costopublico";
            this.costopublico.ReadOnly = true;
            this.costopublico.Width = 125;
            // 
            // btnSalirAlmacen
            // 
            this.btnSalirAlmacen.Location = new System.Drawing.Point(1296, 15);
            this.btnSalirAlmacen.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSalirAlmacen.Name = "btnSalirAlmacen";
            this.btnSalirAlmacen.Size = new System.Drawing.Size(31, 30);
            this.btnSalirAlmacen.TabIndex = 38;
            this.btnSalirAlmacen.Text = "X";
            this.btnSalirAlmacen.UseVisualStyleBackColor = true;
            this.btnSalirAlmacen.Click += new System.EventHandler(this.btnSalirLogin_Click);
            // 
            // frmAlmacen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1341, 756);
            this.Controls.Add(this.btnSalirAlmacen);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.gboxProductos);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmAlmacen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmInventario";
            this.gboxProductos.ResumeLayout(false);
            this.gboxSede.ResumeLayout(false);
            this.gboxSede.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gboxProductos;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ComboBox cboxProducto;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtIGV;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtPrecioNeto;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cboxCodigo;
        private System.Windows.Forms.TextBox txtCostoPublic;
        private System.Windows.Forms.TextBox txtCostoUnit;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox gboxSede;
        private System.Windows.Forms.Label lblCine;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox comboBox3;
        private System.Windows.Forms.ComboBox comboBox4;
        private System.Windows.Forms.TextBox txtCostoAgregado;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSalirGeneral;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.ComboBox cboxPromocion;
        private System.Windows.Forms.Button btnSalirAlmacen;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn producto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn costoagregado;
        private System.Windows.Forms.DataGridViewTextBoxColumn costopublico;
    }
}