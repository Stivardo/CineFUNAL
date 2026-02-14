
namespace CineFUNAL
{
    partial class FrmCartelera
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCartelera));
            this.btnEditarCartelera = new System.Windows.Forms.Button();
            this.btnRegistrarCartelera = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.gboxCartelera = new System.Windows.Forms.GroupBox();
            this.txtDuracion = new System.Windows.Forms.TextBox();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnordenar = new System.Windows.Forms.Button();
            this.btncargar = new System.Windows.Forms.Button();
            this.btnguardar = new System.Windows.Forms.Button();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.cboxCategoria = new System.Windows.Forms.ComboBox();
            this.btEliminar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cboxFormato = new System.Windows.Forms.ComboBox();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.cboxHora = new System.Windows.Forms.ComboBox();
            this.txtNuevaPeli = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.codigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pelicula = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.categoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.formato = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.duracion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnSalirCartelera = new System.Windows.Forms.Button();
            this.gboxCartelera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnEditarCartelera
            // 
            this.btnEditarCartelera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.btnEditarCartelera.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditarCartelera.ForeColor = System.Drawing.Color.Black;
            this.btnEditarCartelera.Location = new System.Drawing.Point(389, 35);
            this.btnEditarCartelera.Name = "btnEditarCartelera";
            this.btnEditarCartelera.Size = new System.Drawing.Size(80, 32);
            this.btnEditarCartelera.TabIndex = 149;
            this.btnEditarCartelera.Text = "Editar";
            this.btnEditarCartelera.UseVisualStyleBackColor = false;
            this.btnEditarCartelera.Click += new System.EventHandler(this.btnEditarCartelera_Click);
            // 
            // btnRegistrarCartelera
            // 
            this.btnRegistrarCartelera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.btnRegistrarCartelera.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrarCartelera.ForeColor = System.Drawing.Color.Black;
            this.btnRegistrarCartelera.Location = new System.Drawing.Point(303, 35);
            this.btnRegistrarCartelera.Name = "btnRegistrarCartelera";
            this.btnRegistrarCartelera.Size = new System.Drawing.Size(80, 32);
            this.btnRegistrarCartelera.TabIndex = 148;
            this.btnRegistrarCartelera.Text = "Registar";
            this.btnRegistrarCartelera.UseVisualStyleBackColor = false;
            this.btnRegistrarCartelera.Click += new System.EventHandler(this.btnRegistrarCartelera_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.label5.Location = new System.Drawing.Point(19, 219);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 20);
            this.label5.TabIndex = 147;
            this.label5.Text = "Hora";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.lblFecha.Location = new System.Drawing.Point(19, 261);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(59, 20);
            this.lblFecha.TabIndex = 23;
            this.lblFecha.Text = "Fecha";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.label12.Location = new System.Drawing.Point(16, 64);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(138, 20);
            this.label12.TabIndex = 146;
            this.label12.Text = "Nombre Pelicula";
            // 
            // dtpFecha
            // 
            this.dtpFecha.CalendarForeColor = System.Drawing.SystemColors.Control;
            this.dtpFecha.CalendarMonthBackground = System.Drawing.Color.White;
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(163, 260);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(137, 24);
            this.dtpFecha.TabIndex = 22;
            // 
            // gboxCartelera
            // 
            this.gboxCartelera.BackColor = System.Drawing.Color.Transparent;
            this.gboxCartelera.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("gboxCartelera.BackgroundImage")));
            this.gboxCartelera.Controls.Add(this.txtDuracion);
            this.gboxCartelera.Controls.Add(this.btnLimpiar);
            this.gboxCartelera.Controls.Add(this.btnordenar);
            this.gboxCartelera.Controls.Add(this.btncargar);
            this.gboxCartelera.Controls.Add(this.btnguardar);
            this.gboxCartelera.Controls.Add(this.pictureBox5);
            this.gboxCartelera.Controls.Add(this.btnRegistrarCartelera);
            this.gboxCartelera.Controls.Add(this.btnEditarCartelera);
            this.gboxCartelera.Controls.Add(this.cboxCategoria);
            this.gboxCartelera.Controls.Add(this.btEliminar);
            this.gboxCartelera.Controls.Add(this.label1);
            this.gboxCartelera.Controls.Add(this.label13);
            this.gboxCartelera.Controls.Add(this.label7);
            this.gboxCartelera.Controls.Add(this.cboxFormato);
            this.gboxCartelera.Controls.Add(this.txtCodigo);
            this.gboxCartelera.Controls.Add(this.lblCodigo);
            this.gboxCartelera.Controls.Add(this.cboxHora);
            this.gboxCartelera.Controls.Add(this.txtNuevaPeli);
            this.gboxCartelera.Controls.Add(this.label12);
            this.gboxCartelera.Controls.Add(this.lblFecha);
            this.gboxCartelera.Controls.Add(this.label5);
            this.gboxCartelera.Controls.Add(this.dtpFecha);
            this.gboxCartelera.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gboxCartelera.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.gboxCartelera.Location = new System.Drawing.Point(15, 12);
            this.gboxCartelera.Name = "gboxCartelera";
            this.gboxCartelera.Size = new System.Drawing.Size(754, 309);
            this.gboxCartelera.TabIndex = 18;
            this.gboxCartelera.TabStop = false;
            this.gboxCartelera.Text = "Registrar Cartelera";
            // 
            // txtDuracion
            // 
            this.txtDuracion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.txtDuracion.ForeColor = System.Drawing.Color.White;
            this.txtDuracion.Location = new System.Drawing.Point(163, 176);
            this.txtDuracion.Multiline = true;
            this.txtDuracion.Name = "txtDuracion";
            this.txtDuracion.Size = new System.Drawing.Size(137, 22);
            this.txtDuracion.TabIndex = 180;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.Black;
            this.btnLimpiar.Location = new System.Drawing.Point(389, 73);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(80, 32);
            this.btnLimpiar.TabIndex = 179;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnordenar
            // 
            this.btnordenar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.btnordenar.Enabled = false;
            this.btnordenar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnordenar.ForeColor = System.Drawing.Color.Black;
            this.btnordenar.Location = new System.Drawing.Point(327, 260);
            this.btnordenar.Name = "btnordenar";
            this.btnordenar.Size = new System.Drawing.Size(98, 42);
            this.btnordenar.TabIndex = 178;
            this.btnordenar.Text = "ORDENAR DATOS";
            this.btnordenar.UseVisualStyleBackColor = false;
            this.btnordenar.Click += new System.EventHandler(this.btnordenar_Click);
            // 
            // btncargar
            // 
            this.btncargar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.btncargar.Enabled = false;
            this.btncargar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncargar.ForeColor = System.Drawing.Color.Black;
            this.btncargar.Location = new System.Drawing.Point(327, 219);
            this.btncargar.Name = "btncargar";
            this.btncargar.Size = new System.Drawing.Size(98, 42);
            this.btncargar.TabIndex = 177;
            this.btncargar.Text = "CARGAR DATOS";
            this.btncargar.UseVisualStyleBackColor = false;
            this.btncargar.Click += new System.EventHandler(this.btncargar_Click);
            // 
            // btnguardar
            // 
            this.btnguardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.btnguardar.Enabled = false;
            this.btnguardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnguardar.ForeColor = System.Drawing.Color.Black;
            this.btnguardar.Location = new System.Drawing.Point(327, 178);
            this.btnguardar.Name = "btnguardar";
            this.btnguardar.Size = new System.Drawing.Size(98, 42);
            this.btnguardar.TabIndex = 174;
            this.btnguardar.Text = "GUARDAR DATOS";
            this.btnguardar.UseVisualStyleBackColor = false;
            this.btnguardar.Click += new System.EventHandler(this.btnguardar_Click);
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(506, 35);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(214, 222);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 171;
            this.pictureBox5.TabStop = false;
            // 
            // cboxCategoria
            // 
            this.cboxCategoria.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.cboxCategoria.ForeColor = System.Drawing.Color.White;
            this.cboxCategoria.FormattingEnabled = true;
            this.cboxCategoria.Items.AddRange(new object[] {
            "ROMANTICA",
            "TERROR",
            "COMEDIA",
            "DRAMA",
            "CIENCIA FICCION"});
            this.cboxCategoria.Location = new System.Drawing.Point(160, 102);
            this.cboxCategoria.Name = "cboxCategoria";
            this.cboxCategoria.Size = new System.Drawing.Size(137, 26);
            this.cboxCategoria.TabIndex = 167;
            // 
            // btEliminar
            // 
            this.btEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.btEliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btEliminar.ForeColor = System.Drawing.Color.Black;
            this.btEliminar.Location = new System.Drawing.Point(303, 73);
            this.btEliminar.Name = "btEliminar";
            this.btEliminar.Size = new System.Drawing.Size(80, 32);
            this.btEliminar.TabIndex = 151;
            this.btEliminar.Text = "Eliminar";
            this.btEliminar.UseVisualStyleBackColor = false;
            this.btEliminar.Click += new System.EventHandler(this.btEliminar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.label1.Location = new System.Drawing.Point(19, 102);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 20);
            this.label1.TabIndex = 166;
            this.label1.Text = "Categoria";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.label13.Location = new System.Drawing.Point(16, 136);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(76, 20);
            this.label13.TabIndex = 163;
            this.label13.Text = "Formato";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.label7.Location = new System.Drawing.Point(19, 178);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(81, 20);
            this.label7.TabIndex = 164;
            this.label7.Text = "Duracion";
            // 
            // cboxFormato
            // 
            this.cboxFormato.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.cboxFormato.ForeColor = System.Drawing.Color.White;
            this.cboxFormato.FormattingEnabled = true;
            this.cboxFormato.Items.AddRange(new object[] {
            "2D, DOBLADO",
            "3D, DOBLADO",
            "2D, SUB T.",
            "3D, SUB T.",
            "2D",
            "3D"});
            this.cboxFormato.Location = new System.Drawing.Point(160, 136);
            this.cboxFormato.Name = "cboxFormato";
            this.cboxFormato.Size = new System.Drawing.Size(137, 26);
            this.cboxFormato.TabIndex = 161;
            // 
            // txtCodigo
            // 
            this.txtCodigo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.txtCodigo.ForeColor = System.Drawing.Color.White;
            this.txtCodigo.Location = new System.Drawing.Point(160, 31);
            this.txtCodigo.Multiline = true;
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(137, 22);
            this.txtCodigo.TabIndex = 153;
            this.txtCodigo.Text = "1";
            this.txtCodigo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCodigo.TextChanged += new System.EventHandler(this.txtCodigo_TextChanged);
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.BackColor = System.Drawing.Color.Transparent;
            this.lblCodigo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodigo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(176)))), ((int)(((byte)(242)))));
            this.lblCodigo.Location = new System.Drawing.Point(16, 35);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(65, 20);
            this.lblCodigo.TabIndex = 152;
            this.lblCodigo.Text = "Codigo";
            // 
            // cboxHora
            // 
            this.cboxHora.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.cboxHora.ForeColor = System.Drawing.Color.White;
            this.cboxHora.FormattingEnabled = true;
            this.cboxHora.Items.AddRange(new object[] {
            "4:45 PM",
            "6:30 PM",
            "8:30 PM",
            "10:15 PM",
            "12:00 PM"});
            this.cboxHora.Location = new System.Drawing.Point(163, 219);
            this.cboxHora.Name = "cboxHora";
            this.cboxHora.Size = new System.Drawing.Size(137, 26);
            this.cboxHora.TabIndex = 151;
            // 
            // txtNuevaPeli
            // 
            this.txtNuevaPeli.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(41)))), ((int)(((byte)(86)))));
            this.txtNuevaPeli.ForeColor = System.Drawing.Color.White;
            this.txtNuevaPeli.Location = new System.Drawing.Point(160, 61);
            this.txtNuevaPeli.Multiline = true;
            this.txtNuevaPeli.Name = "txtNuevaPeli";
            this.txtNuevaPeli.Size = new System.Drawing.Size(137, 22);
            this.txtNuevaPeli.TabIndex = 150;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.Snow;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.codigo,
            this.pelicula,
            this.categoria,
            this.formato,
            this.duracion,
            this.hora,
            this.fecha});
            this.dataGridView1.GridColor = System.Drawing.Color.DodgerBlue;
            this.dataGridView1.Location = new System.Drawing.Point(26, 327);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(743, 138);
            this.dataGridView1.TabIndex = 170;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // codigo
            // 
            this.codigo.HeaderText = "Codigo";
            this.codigo.Name = "codigo";
            // 
            // pelicula
            // 
            this.pelicula.HeaderText = "Nombre Pelicula";
            this.pelicula.Name = "pelicula";
            // 
            // categoria
            // 
            this.categoria.HeaderText = "Categoria";
            this.categoria.Name = "categoria";
            // 
            // formato
            // 
            this.formato.HeaderText = "Formato";
            this.formato.Name = "formato";
            this.formato.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.formato.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // duracion
            // 
            this.duracion.HeaderText = "Duracion";
            this.duracion.Name = "duracion";
            // 
            // hora
            // 
            this.hora.HeaderText = "Hora";
            this.hora.Name = "hora";
            // 
            // fecha
            // 
            this.fecha.HeaderText = "Fecha";
            this.fecha.Name = "fecha";
            // 
            // btnSalirCartelera
            // 
            this.btnSalirCartelera.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalirCartelera.ForeColor = System.Drawing.Color.Black;
            this.btnSalirCartelera.Location = new System.Drawing.Point(757, 1);
            this.btnSalirCartelera.Name = "btnSalirCartelera";
            this.btnSalirCartelera.Size = new System.Drawing.Size(26, 27);
            this.btnSalirCartelera.TabIndex = 181;
            this.btnSalirCartelera.Text = "X";
            this.btnSalirCartelera.UseVisualStyleBackColor = true;
            this.btnSalirCartelera.Click += new System.EventHandler(this.btnSalirAlmacen_Click);
            // 
            // FrmCartelera
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(784, 475);
            this.Controls.Add(this.btnSalirCartelera);
            this.Controls.Add(this.gboxCartelera);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmCartelera";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmCartelera";
            this.Load += new System.EventHandler(this.FrmCartelera_Load);
            this.gboxCartelera.ResumeLayout(false);
            this.gboxCartelera.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnEditarCartelera;
        private System.Windows.Forms.Button btnRegistrarCartelera;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.GroupBox gboxCartelera;
        private System.Windows.Forms.TextBox txtNuevaPeli;
        private System.Windows.Forms.ComboBox cboxHora;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.Button btEliminar;
        private System.Windows.Forms.ComboBox cboxCategoria;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cboxFormato;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Button btnordenar;
        private System.Windows.Forms.Button btncargar;
        private System.Windows.Forms.Button btnguardar;
        private System.Windows.Forms.DataGridViewTextBoxColumn codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn pelicula;
        private System.Windows.Forms.DataGridViewTextBoxColumn categoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn formato;
        private System.Windows.Forms.DataGridViewTextBoxColumn duracion;
        private System.Windows.Forms.DataGridViewTextBoxColumn hora;
        private System.Windows.Forms.DataGridViewTextBoxColumn fecha;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.TextBox txtDuracion;
        private System.Windows.Forms.Button btnSalirCartelera;
    }
}