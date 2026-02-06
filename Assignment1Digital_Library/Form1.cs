using Microsoft.Data.SqlClient;
using System.Data;

namespace Assignment1Digital_Library
{
    public partial class DigitalLibraryForm : Form
    {
        DataSet ds = new DataSet();
        SqlDataAdapter parentAdapter = new SqlDataAdapter();
        SqlDataAdapter childAdapter = new SqlDataAdapter();
        BindingSource bsParent = new BindingSource();
        BindingSource bsChild = new BindingSource();

        string connectionString = @"Server=DESKTOP-EM0KFCP\SQLEXPRESS;Database=Digital_Library;Integrated Security=true;TrustServerCertificate=true;";

        public DigitalLibraryForm()
        {
            InitializeComponent();
        }

        private void DigitalLibraryForm_Load(object sender, EventArgs e)
        {
            dtpBorrowDate.Visible = false;
            dtpReturnDate.Visible = false;
            lblBorrowDate.Visible = false;
            lblReturnDate.Visible = false;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Load Parent Table (Subscribers)
                    parentAdapter.SelectCommand = new SqlCommand("SELECT * FROM Library_subscribers;", con);
                    parentAdapter.Fill(ds, "Library_subscribers");

                    // Load Child Table (Borrowings)
                    childAdapter.SelectCommand = new SqlCommand("SELECT * FROM Borrowings;", con);
                    childAdapter.Fill(ds, "Borrowings");

                    // Bind Parent Table to DataGridView
                    bsParent.DataSource = ds.Tables["Library_subscribers"];
                    dataGridViewParent.DataSource = bsParent;

                    // Define Relation between Library_subscribers and Borrowings
                    DataColumn parentColumn = ds.Tables["Library_subscribers"].Columns["lsID"];
                    DataColumn childColumn = ds.Tables["Borrowings"].Columns["lsID"];
                    DataRelation relation = new DataRelation("FK_Library_subscribers_Borrowings", parentColumn, childColumn, true);
                    ds.Relations.Add(relation);

                    // Bind Child Table (Borrowings) to Parent Selection
                    bsChild.DataSource = bsParent;
                    bsChild.DataMember = "FK_Library_subscribers_Borrowings";
                    dataGridViewChild.DataSource = bsChild;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private bool isAddingConfirmation = false;

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!isAddingConfirmation)  //first click
            {
                dtpBorrowDate.Visible = true;
                dtpReturnDate.Visible = true;
                lblBorrowDate.Visible = true;
                lblReturnDate.Visible = true;

                isAddingConfirmation = true;
                MessageBox.Show("Please select the borrowing and return dates, then click ADD again.");
                return;
            }
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Check if the borrowing record already exists
                    SqlCommand checkCommand = new SqlCommand(
                        "SELECT COUNT(*) FROM Borrowings WHERE bookID = @bookID AND lsID = @lsID;", con);
                    checkCommand.Parameters.AddWithValue("@bookID", txtBookID.Text);
                    checkCommand.Parameters.AddWithValue("@lsID", txtUserID.Text);

                    int count = (int)checkCommand.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Error: This book is already borrowed by this user!");
                        return;
                    }

                    // Check if the dates are valid
                    if (dtpReturnDate.Value < dtpBorrowDate.Value)
                    {
                        MessageBox.Show("Error: The Return Date cannot be earlier than the Borrow Date!", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Insert the borrowing record
                    SqlCommand insertCommand = new SqlCommand(
                        "INSERT INTO Borrowings (bookID, lsID, borrowDate, returnDate, statusID) VALUES (@bookID, @lsID, @borrowDate, @returnDate, @statusID);", con);

                    insertCommand.Parameters.AddWithValue("@bookID", txtBookID.Text);
                    insertCommand.Parameters.AddWithValue("@lsID", txtUserID.Text);
                    insertCommand.Parameters.AddWithValue("@borrowDate", dtpBorrowDate.Value);
                    insertCommand.Parameters.AddWithValue("@returnDate", dtpReturnDate.Value);
                    insertCommand.Parameters.AddWithValue("@statusID", 1); // Assuming 1 means "borrowed"

                    insertCommand.ExecuteNonQuery();
                    MessageBox.Show("Borrowing record added successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                dtpBorrowDate.Visible = false;
                dtpReturnDate.Visible = false;
                lblBorrowDate.Visible = false;
                lblReturnDate.Visible = false;

                isAddingConfirmation = false;
            }
        }

        private bool isUpdateConfirmation = false;

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!isUpdateConfirmation) // first click
            { 
                dtpBorrowDate.Visible = true;
                dtpReturnDate.Visible = true;
                lblBorrowDate.Visible = true;
                lblReturnDate.Visible = true;

                // require second click
                isUpdateConfirmation = true;
                MessageBox.Show("Please select the new borrowing and return dates, then click UPDATE again.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlCommand checkCommand = new SqlCommand(
                        "SELECT COUNT(*) FROM Borrowings WHERE bookID = @bookID AND lsID = @lsID;", con);

                    checkCommand.Parameters.AddWithValue("@bookID", txtBookID.Text);
                    checkCommand.Parameters.AddWithValue("@lsID", txtUserID.Text);

                    int count = (int)checkCommand.ExecuteScalar(); // count = number of records

                    if (count == 0)
                    {
                        MessageBox.Show("No borrowing record found!");
                        return; // Exit
                    }

                    if (dtpReturnDate.Value < dtpBorrowDate.Value)
                    {
                        MessageBox.Show("Error: The Return Date cannot be earlier than the Borrow Date!\n Please enter a valid date next time.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    SqlCommand updateCommand = new SqlCommand(
                        "UPDATE Borrowings SET borrowDate = @borrowDate, returnDate = @returnDate WHERE bookID = @bookID AND lsID = @lsID;", con);

                    updateCommand.Parameters.AddWithValue("@bookID", txtBookID.Text);
                    updateCommand.Parameters.AddWithValue("@lsID", txtUserID.Text);
                    updateCommand.Parameters.AddWithValue("@borrowDate", dtpBorrowDate.Value);
                    updateCommand.Parameters.AddWithValue("@returnDate", dtpReturnDate.Value);

                    int rowsAffected = updateCommand.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Borrowing record updated successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Failed to update the borrowing record.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                //hide calendars
                dtpBorrowDate.Visible = false;
                dtpReturnDate.Visible = false;
                lblBorrowDate.Visible = false;
                lblReturnDate.Visible = false;

                // Reset flag for next time
                isUpdateConfirmation = false;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Check if the borrowing record exists before deleting
                    SqlCommand checkCommand = new SqlCommand(
                        "SELECT COUNT(*) FROM Borrowings WHERE bookID = @bookID AND lsID = @lsID;", con);
                    checkCommand.Parameters.AddWithValue("@bookID", txtBookID.Text);
                    checkCommand.Parameters.AddWithValue("@lsID", txtUserID.Text);

                    int count = (int)checkCommand.ExecuteScalar();
                    if (count == 0)
                    {
                        MessageBox.Show("No borrowing record found to delete!");
                        return;
                    }

                    // Delete the borrowing record
                    SqlCommand deleteCommand = new SqlCommand(
                        "DELETE FROM Borrowings WHERE bookID = @bookID AND lsID = @lsID;", con);
                    deleteCommand.Parameters.AddWithValue("@bookID", txtBookID.Text);
                    deleteCommand.Parameters.AddWithValue("@lsID", txtUserID.Text);

                    int rowsAffected = deleteCommand.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Borrowing record deleted successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete the borrowing record.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
