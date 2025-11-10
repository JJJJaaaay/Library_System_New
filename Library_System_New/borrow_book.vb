Imports Microsoft.Data.SqlClient

Public Class borrow_book
    Private Sub borrow_book_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CreateBooksTable()
        LoadBooksData()
    End Sub

    Private Sub CreateBooksTable()
        Dim connectionString As String = "Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Database=LibraryDB;"

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()

                ' Create books1 table if it doesn't exist
                Dim createTable As String = "
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='books1' AND xtype='U')
                    CREATE TABLE books1 (
                        [Book Id] INT PRIMARY KEY IDENTITY(1,1),
                        [Title] NVARCHAR(100),
                        [Author] NVARCHAR(100),
                        [Genre] NVARCHAR(50),
                        [Date Added] DATE DEFAULT GETDATE()
                    );"

                Using cmd As New SqlCommand(createTable, connection)
                    cmd.ExecuteNonQuery()
                End Using

                ' Insert sample data if table is empty
                Dim insertData As String = "
                    IF NOT EXISTS (SELECT * FROM books1)
                    INSERT INTO books1 ([Title], [Author], [Genre]) VALUES 
                    ('The Great Gatsby', 'F. Scott Fitzgerald', 'Fiction'),
                    ('To Kill a Mockingbird', 'Harper Lee', 'Fiction'),
                    ('1984', 'George Orwell', 'Science Fiction'),
                    ('Pride and Prejudice', 'Jane Austen', 'Romance'),
                    ('The Hobbit', 'J.R.R. Tolkien', 'Fantasy');"

                Using cmd As New SqlCommand(insertData, connection)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error creating books table: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadBooksData()
        Dim connectionString As String = "Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Database=LibraryDB;"

        Try
            Using connection As New SqlConnection(connectionString)
                Using adapter As New SqlDataAdapter("SELECT * FROM books1", connection)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    DataGridView1.DataSource = table
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading books data: " & ex.Message)
        End Try
    End Sub
End Class