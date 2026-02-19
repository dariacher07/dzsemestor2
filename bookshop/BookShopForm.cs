namespace bookshop
{
    public partial class BookShopForm : Form
    {
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void InitializeComponent()
        {
            menuBook = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            menuSave = new ToolStripMenuItem();
            книгаToolStripMenuItem = new ToolStripMenuItem();
            menuAdd = new ToolStripMenuItem();
            menuEdit = new ToolStripMenuItem();
            menuDelete = new ToolStripMenuItem();
            Info = new DataGridView();
            КарточкаКниги = new GroupBox();
            AvailabilityDiscounts2 = new RadioButton();
            AvailabilityDiscounts1 = new RadioButton();
            Sale = new Label();
            GenreBox = new ComboBox();
            Genre = new Label();
            AuthorBox = new ComboBox();
            Author = new Label();
            TitleBook = new ComboBox();
            Название = new Label();
            menuBook.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Info).BeginInit();
            КарточкаКниги.SuspendLayout();
            SuspendLayout();
            // 
            // menuBook
            // 
            menuBook.ImageScalingSize = new Size(20, 20);
            menuBook.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, книгаToolStripMenuItem });
            menuBook.Location = new Point(0, 0);
            menuBook.Name = "menuBook";
            menuBook.Size = new Size(1207, 28);
            menuBook.TabIndex = 0;
            menuBook.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuSave });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(58, 24);
            файлToolStripMenuItem.Text = "файл";
            // 
            // menuSave
            // 
            menuSave.Name = "menuSave";
            menuSave.Size = new Size(166, 26);
            menuSave.Text = "Сохранить";
            menuSave.Click += menuSave_Click;
            // 
            // книгаToolStripMenuItem
            // 
            книгаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuAdd, menuEdit, menuDelete });
            книгаToolStripMenuItem.Name = "книгаToolStripMenuItem";
            книгаToolStripMenuItem.Size = new Size(64, 24);
            книгаToolStripMenuItem.Text = "Книга";
            // 
            // menuAdd
            // 
            menuAdd.Name = "menuAdd";
            menuAdd.Size = new Size(161, 26);
            menuAdd.Text = "Добавить";
            menuAdd.Click += menuAdd_Click;
            // 
            // menuEdit
            // 
            menuEdit.Name = "menuEdit";
            menuEdit.Size = new Size(161, 26);
            menuEdit.Text = "Изменить";
            menuEdit.Click += menuEdit_Click;
            // 
            // menuDelete
            // 
            menuDelete.Name = "menuDelete";
            menuDelete.Size = new Size(161, 26);
            menuDelete.Text = "Удалить";
            menuDelete.Click += menuDelete_Click;
            // 
            // Info
            // 
            Info.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Info.Location = new Point(0, 31);
            Info.Name = "Info";
            Info.RowHeadersWidth = 51;
            Info.Size = new Size(681, 408);
            Info.TabIndex = 1;
            Info.SelectionChanged += Info_SelectionChanged;
            // 
            // КарточкаКниги
            // 
            КарточкаКниги.Controls.Add(AvailabilityDiscounts2);
            КарточкаКниги.Controls.Add(AvailabilityDiscounts1);
            КарточкаКниги.Controls.Add(Sale);
            КарточкаКниги.Controls.Add(GenreBox);
            КарточкаКниги.Controls.Add(Genre);
            КарточкаКниги.Controls.Add(AuthorBox);
            КарточкаКниги.Controls.Add(Author);
            КарточкаКниги.Controls.Add(TitleBook);
            КарточкаКниги.Controls.Add(Название);
            КарточкаКниги.Location = new Point(687, 31);
            КарточкаКниги.Name = "КарточкаКниги";
            КарточкаКниги.Size = new Size(520, 391);
            КарточкаКниги.TabIndex = 2;
            КарточкаКниги.TabStop = false;
            КарточкаКниги.Text = "Карточка";
            // 
            // AvailabilityDiscounts2
            // 
            AvailabilityDiscounts2.AutoSize = true;
            AvailabilityDiscounts2.Location = new Point(140, 219);
            AvailabilityDiscounts2.Name = "AvailabilityDiscounts2";
            AvailabilityDiscounts2.Size = new Size(55, 24);
            AvailabilityDiscounts2.TabIndex = 8;
            AvailabilityDiscounts2.TabStop = true;
            AvailabilityDiscounts2.Text = "Нет";
            AvailabilityDiscounts2.UseVisualStyleBackColor = true;
            // 
            // AvailabilityDiscounts1
            // 
            AvailabilityDiscounts1.AutoSize = true;
            AvailabilityDiscounts1.Location = new Point(140, 189);
            AvailabilityDiscounts1.Name = "AvailabilityDiscounts1";
            AvailabilityDiscounts1.Size = new Size(59, 24);
            AvailabilityDiscounts1.TabIndex = 7;
            AvailabilityDiscounts1.TabStop = true;
            AvailabilityDiscounts1.Text = "Есть";
            AvailabilityDiscounts1.UseVisualStyleBackColor = true;
            // 
            // Sale
            // 
            Sale.AutoSize = true;
            Sale.Location = new Point(38, 193);
            Sale.Name = "Sale";
            Sale.Size = new Size(57, 20);
            Sale.TabIndex = 6;
            Sale.Text = "Скидка";
            // 
            // GenreBox
            // 
            GenreBox.FormattingEnabled = true;
            GenreBox.Location = new Point(130, 125);
            GenreBox.Name = "GenreBox";
            GenreBox.Size = new Size(151, 28);
            GenreBox.TabIndex = 5;
            GenreBox.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // Genre
            // 
            Genre.AutoSize = true;
            Genre.Location = new Point(38, 125);
            Genre.Name = "Genre";
            Genre.Size = new Size(48, 20);
            Genre.TabIndex = 4;
            Genre.Text = "Жанр";
            // 
            // AuthorBox
            // 
            AuthorBox.FormattingEnabled = true;
            AuthorBox.Location = new Point(130, 70);
            AuthorBox.Name = "AuthorBox";
            AuthorBox.Size = new Size(151, 28);
            AuthorBox.TabIndex = 3;
            // 
            // Author
            // 
            Author.AutoSize = true;
            Author.Location = new Point(37, 78);
            Author.Name = "Author";
            Author.Size = new Size(51, 20);
            Author.TabIndex = 2;
            Author.Text = "Автор";
            Author.Click += label1_Click;
            // 
            // TitleBook
            // 
            TitleBook.FormattingEnabled = true;
            TitleBook.Location = new Point(130, 26);
            TitleBook.Name = "TitleBook";
            TitleBook.Size = new Size(151, 28);
            TitleBook.TabIndex = 1;
            // 
            // Название
            // 
            Название.AutoSize = true;
            Название.Location = new Point(26, 34);
            Название.Name = "Название";
            Название.Size = new Size(77, 20);
            Название.TabIndex = 0;
            Название.Text = "Название";
            // 
            // BookShopForm
            // 
            ClientSize = new Size(1207, 482);
            Controls.Add(Info);
            Controls.Add(КарточкаКниги);
            Controls.Add(menuBook);
            MainMenuStrip = menuBook;
            Name = "BookShopForm";
            menuBook.ResumeLayout(false);
            menuBook.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Info).EndInit();
            КарточкаКниги.ResumeLayout(false);
            КарточкаКниги.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        private void listbooks_Load(object sender, EventArgs e)
        {

        }

        private void изменитьToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private MenuStrip menuBook;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem menuSave;
        private ToolStripMenuItem книгаToolStripMenuItem;
        private ToolStripMenuItem menuAdd;
        private ToolStripMenuItem menuEdit;
        private DataGridView Info;
        private GroupBox КарточкаКниги;
        private Label Название;
        private ComboBox TitleBook;
        private Label Author;
        private ComboBox GenreBox;
        private Label Genre;
        private ComboBox AuthorBox;
        private RadioButton AvailabilityDiscounts2;
        private RadioButton AvailabilityDiscounts1;
        private Label Sale;
        private ToolStripMenuItem menuDelete;

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private List<Author> authors;
        private List<Genre> genres;
        private List<Book> books;

        public BookShopForm()
        {
            InitializeComponent();
            LoadData();
            PopulateControls();
            SetupDataGridView();
        }
        private void LoadData()
        {
            authors = DataFromFile.LoadAuthors("authors.txt");
            genres = DataFromFile.LoadGenres("genres.txt");
            books = DataFromFile.LoadBooks("books.txt", authors, genres);
        }
        private void PopulateControls()
        {
            AuthorBox.DataSource = authors;
            GenreBox.DataSource = genres;
            TitleBook.Text = string.Empty;
            AvailabilityDiscounts2.Checked = true;
        }
        private void SetupDataGridView()
        {
            Info.AutoGenerateColumns = false;
            Info.Columns.Clear();
            Info.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            Info.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 50
            });

            Info.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Название",
                Width = 200
            });

            Info.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Автор",
                Width = 150
            });
            Info.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Жанр",
                Width = 150
            });

            Info.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "Sale",
                HeaderText = "Скидка",
                Width = 70
            });

            RefreshGrid();
        }
        private void RefreshGrid()
        {
            Info.DataSource = null;
            Info.DataSource = books;
            foreach (DataGridViewRow row in Info.Rows)
            {
                if (row.DataBoundItem is Book book)
                {
                    if (Info.Columns.Count > 2)
                        row.Cells[2].Value = book.Author?.Name;

                    if (Info.Columns.Count > 3)
                        row.Cells[3].Value = book.Genre?.Name;
                }
            }
        }
        private void Info_SelectionChanged(object sender, EventArgs e)
        {
            if (Info.SelectedRows.Count > 0 && Info.SelectedRows[0].Index >= 0)
            {
                Book selectedBook = Info.SelectedRows[0].DataBoundItem as Book;
                if (selectedBook is not null)
                {
                    TitleBook.Text = selectedBook.Name;
                    AuthorBox.SelectedItem = selectedBook.Author;
                    GenreBox.SelectedItem = selectedBook.Genre;

                    if (selectedBook.Sale)
                        AvailabilityDiscounts1.Checked = true;
                    else
                        AvailabilityDiscounts2.Checked = true;
                }
            }
        }
        private void menuSave_Click(object sender, EventArgs e)
        {
            DataFromFile.SaveAuthors("authors.txt", authors);
            DataFromFile.SaveGenres("genres.txt", genres);
            DataFromFile.SaveBooks("books.txt", books);
            MessageBox.Show("Данные сохранены!");
        }
        private void menuAdd_Click(object sender, EventArgs e)
        {
            if (authors.Count == 0 || genres.Count == 0)
            {
                MessageBox.Show("Нет автора или жанра");
                return;
            }
            var newAuthor = AuthorBox.SelectedItem as Author ?? authors[0];
            var newGenre = GenreBox.SelectedItem as Genre ?? genres[0];

            int newId = books.Count > 0 ? books.Max(b => b.Id) + 1 : 1;
            string newName = TitleBook.Text;
            if (string.IsNullOrWhiteSpace(newName)) newName = "Новая книга";
            var newBook = new Book(newId, newName, newAuthor, newGenre, AvailabilityDiscounts1.Checked);
            books.Add(newBook);
            RefreshGrid();
            MessageBox.Show("Книга добавлена!");
        }
        private void menuEdit_Click(object sender, EventArgs e)
        {
            if (Info.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите книгу.");
                return;
            }

            Book selectedBook = Info.SelectedRows[0].DataBoundItem as Book;
            if (selectedBook != null)
            {
                selectedBook.Name = TitleBook.Text;
                selectedBook.Author = AuthorBox.SelectedItem as Author;
                selectedBook.Genre = GenreBox.SelectedItem as Genre;
                selectedBook.Sale = AvailabilityDiscounts1.Checked;

                RefreshGrid();
                MessageBox.Show("Книга изменена");
            }
        }
        private void menuDelete_Click(object sender, EventArgs e)
        {
            if (Info.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите книгу для удаления");
                return;
            }

            Book selectedBook = Info.SelectedRows[0].DataBoundItem as Book;
            if (selectedBook != null)
            {
                books.Remove(selectedBook);
                RefreshGrid();
                MessageBox.Show("Книга удалена");
            }
        }
    }
}
