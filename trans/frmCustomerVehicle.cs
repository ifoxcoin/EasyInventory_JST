using standard.classes;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using System.Data;
using System.Collections.Generic;
using System.Drawing;

namespace standard.trans
{

    public class frmCustomerVehicle : Form
    {
        private int _soid = 0;
        private IContainer components = null;

        // Reference to the existing Sales Order form
        private frmSalesOrder _salesOrderForm;

        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private DateTimePicker dtpfdate;
        private BindingSource vehicleBindingSource;
        private DataGridView dataGridView1;
        private TableLayoutPanel tableLayoutPanel3;
        private mylib.lightbutton cmdUpdate;
        private mylib.lightbutton lightbutton1;
        private ComboBox comboBox1;
        private Label label1;
        private Label label2;
        private BindingSource uspGetCustomerVehicleDetailinSalesorderResultBindingSource;
        private bool cityAscending = true;
        private DataGridViewTextBoxColumn soidDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn sodateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn vhidDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ledidDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn Select;
        private DataGridViewTextBoxColumn ledaddress2DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn lednameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn vhnumberDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn leddeliveryorderDataGridViewTextBoxColumn;
        private DataGridViewComboBoxColumn update_vh_number;
        private DataGridViewTextBoxColumn update_led_deliveryorder;
        private DataGridViewButtonColumn btnUpdateVehicleNo;
        private CheckBox checkBox1;
        private bool customerAscending = true;

        public int soid
        {
            get
            {
                return _soid;
            }
            set
            {
                _soid = value;
            }
        }

        // Default constructor
        public frmCustomerVehicle() : this(null)
        {
        }

        // Constructor that receives the existing Sales Order form
        public frmCustomerVehicle(frmSalesOrder salesOrderForm)
        {
            InitializeComponent();

            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            dataGridView1.CellPainting += dataGridView1_CellPainting;
            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.ColumnHeaderMouseClick += dataGridView1_ColumnHeaderMouseClick;
            dataGridView1.DataBindingComplete += dataGridView1_DataBindingComplete;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;

            // Style the row-level Update button.
            btnUpdateVehicleNo.FlatStyle = FlatStyle.Standard;

            btnUpdateVehicleNo.DefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            btnUpdateVehicleNo.DefaultCellStyle.ForeColor = Color.FromArgb(41, 66, 122);

            btnUpdateVehicleNo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 230, 245);
            btnUpdateVehicleNo.DefaultCellStyle.SelectionForeColor = Color.FromArgb(41, 66, 122);

            btnUpdateVehicleNo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            btnUpdateVehicleNo.DefaultCellStyle.Font = new Font("Tahoma", 12F, FontStyle.Bold);

            btnUpdateVehicleNo.DefaultCellStyle.Padding = new Padding(3);

            // Disable manual row resizing
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;

            // Store the Sales Order form reference
            _salesOrderForm = salesOrderForm;

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.DisplayMember = "vh_number";
            comboBox1.ValueMember = "vh_id";



        }

        private void frmItemlist_Load(object sender, EventArgs e)
        {
            if (_soid > 0)
            {
                LoadData(DateTime.Today);
            }
        }

        private void frmCustomerVehicle_Load(object sender, EventArgs e)
        {
            dtpfdate.Value = DateTime.Today;
            LoadData(DateTime.Today);
        }
        private class TallyImportResult
        {
            public int Created { get; set; }
            public int Altered { get; set; }
            public int Failed { get; set; }
            public List<string> ErrorMessages { get; set; }

            public TallyImportResult()
            {
                ErrorMessages = new List<string>();
            }
        }
        private void LoadData(DateTime date)
        {
            try
            {
                using (var inventoryDataContext = new InventoryDataContext())
                {

                    // Load grid records.
                    uspGetCustomerVehicleDetailinSalesorderResultBindingSource.DataSource = inventoryDataContext.usp_GetCustomerVehicleDetailinSalesorder(date).ToList();

                    // Load actual vehicles for the grid ComboBox.
                    var vehicles = inventoryDataContext.vehicles.OrderBy(vh => vh.vh_number).ToList();

                    vehicleBindingSource.DataSource = vehicles;

                    // Create a separate data source for the top ComboBox.
                    DataTable vehicleTable = new DataTable();

                    vehicleTable.Columns.Add("vh_id", typeof(int));
                    vehicleTable.Columns.Add("vh_number", typeof(string));

                    // Add actual vehicle numbers.
                    foreach (var vehicle in vehicles)
                    {
                        vehicleTable.Rows.Add(vehicle.vh_id, vehicle.vh_number);
                    }

                    comboBox1.DataSource = vehicleTable;
                    comboBox1.DisplayMember = "vh_number";
                    comboBox1.ValueMember = "vh_id";
                    comboBox1.SelectedIndex = 0;


                    // Always show Select after loading.
                    comboBox1.SelectedValue = 0;
                }

                // Reset checkboxes and delivery order fields.
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    row.Cells["Select"].Value = false;
                    row.Cells["update_vh_number"].Value = (long?)0;
                    row.Cells["update_led_deliveryorder"].Value = "";
                }
               
                dataGridView1.Refresh();

                
            }


            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dataGridView1.Columns[e.ColumnIndex].Name == "btnUpdateVehicleNo")
            {
                UpdateVehicleAndDeliveryOrder(e.RowIndex);
            }
        }


        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                    continue;

                bool isConverted = Convert.ToBoolean(row.Tag ?? false);

                // Checked: Enable all checkboxes.
                // Unchecked: Enable only non-converted records.
                bool isReadOnly = !checkBox1.Checked && isConverted;

                row.Cells["Select"].ReadOnly = isReadOnly;

                row.Cells["Select"].Style.BackColor = isReadOnly ? Color.FromArgb(224, 224, 224) : Color.White;

                // Clear selection when disabling a checkbox.
                if (isReadOnly)
                {
                    row.Cells["Select"].Value = false;
                }
            }

            dataGridView1.Refresh();
        }



        private void dataGridView1_DataBindingComplete( object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                using (var db = new InventoryDataContext())
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        // Reset custom cell colors first.
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            cell.Style.BackColor = Color.Empty;
                            cell.Style.ForeColor = Color.Empty;
                            cell.Style.SelectionBackColor = Color.Empty;
                            cell.Style.SelectionForeColor = Color.Empty;
                        }

                        var item = row.DataBoundItem as usp_GetCustomerVehicleDetailinSalesorderResult;

                        if (item == null)
                            continue;

                        long soId = item.so_id;

                        var salesOrder = db.usp_salesorderSelect(soId, null, null, null, null, null).FirstOrDefault();


                        if (salesOrder != null)
                        {
                            bool isConverted = salesOrder.so_isclose == true;

                            // Store converted status for later use.
                            row.Tag = isConverted;

                            DataGridViewCell cityCell = row.Cells["ledaddress2DataGridViewTextBoxColumn"];

                            if (isConverted)
                            {
                                // Already converted - Green City text.
                                cityCell.Style.ForeColor = Color.Green;
                                cityCell.Style.SelectionForeColor = Color.Green;
                            }
                            else
                            {
                                // Not converted - Red City text.
                                cityCell.Style.ForeColor = Color.Red;
                                cityCell.Style.SelectionForeColor = Color.Red;
                            }

                            // Select DL No checked = Enable ALL records.
                            // Unchecked = Disable only converted records.
                            row.Cells["Select"].ReadOnly = !checkBox1.Checked && isConverted;

                            row.Cells["Select"].Value = false;

                            row.Cells["Select"].Style.BackColor = row.Cells["Select"].ReadOnly ? Color.FromArgb(224, 224, 224) : Color.White;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error highlighting converted records: " + ex.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void UpdateVehicleAndDeliveryOrder(int rowIndex)
        {
            try
            {
                // Commit the current dropdown/textbox values.
                dataGridView1.EndEdit();
                uspGetCustomerVehicleDetailinSalesorderResultBindingSource.EndEdit();

                DataGridViewRow row = dataGridView1.Rows[rowIndex];

                // 1. Validate Vehicle Number.
                int vehicleId;

                object vehicleValue = row.Cells["update_vh_number"].Value;

                if (vehicleValue == null || !int.TryParse(Convert.ToString(vehicleValue), out vehicleId) || vehicleId <= 0)
                {
                    MessageBox.Show("Please select a Vehicle No.", "Vehicle No. Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    dataGridView1.CurrentCell = row.Cells["update_vh_number"];
                    dataGridView1.Focus();
                    return;
                }

                // 2. Validate DL Order Number.
                string deliveryOrder = Convert.ToString(row.Cells["update_led_deliveryorder"].Value);

                if (string.IsNullOrWhiteSpace(deliveryOrder))
                {
                    MessageBox.Show("Please enter the DL Order No.", "DL Order No. Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    dataGridView1.CurrentCell = row.Cells["update_led_deliveryorder"];
                    dataGridView1.Focus();
                    return;
                }

                // 3. Get Ledger ID.
                int ledgerId = Convert.ToInt32(row.Cells["ledidDataGridViewTextBoxColumn"].Value);

                using (var db = new InventoryDataContext())
                {
                    // Get selected vehicle.
                    var selectedVehicle = db.vehicles.SingleOrDefault(v => v.vh_id == vehicleId);

                    if (selectedVehicle == null)
                    {
                        MessageBox.Show("Selected Vehicle No. was not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        return;
                    }

                    // Get corresponding Ledger record.
                    var ledger = db.ledgermasters.SingleOrDefault(l => l.led_id == ledgerId);

                    if (ledger == null)
                    {
                        MessageBox.Show("Ledger record was not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        return;
                    }

                    // 4. Update Vehicle and DL Order Number.
                    ledger.vh_id = vehicleId;
                    ledger.led_vehicleno = selectedVehicle.vh_number;
                    ledger.led_deliveryorder = deliveryOrder;

                    // 5. Existing Ledger update stored procedure.
                    db.usp_ledgermasterUpdate(ledgerId, ledger.led_agid, ledger.led_accountcode, ledger.led_accounttype, ledger.led_name, ledger.led_stlname, ledger.led_address, ledger.led_address1, ledger.led_shippingaddress1, ledger.led_shippingaddress2, ledger.led_address2, ledger.led_state, ledger.led_tname, ledger.led_taddress, ledger.led_taddress1, ledger.led_taddress2, ledger.led_pincode,
                        ledger.led_transport, ledger.led_ownerphone, ledger.led_ownername, ledger.led_managername, ledger.led_managerphone, ledger.led_deliveryorder, ledger.led_vehicleno, ledger.led_tin, ledger.led_isfreight, ledger.led_check, ledger.led_cst, ledger.led_refno, global.ucode, global.comid, ledger.rt_id, ledger.vh_id,
                        global.sysdate, ledger.led_ratetype, ledger.led_disper);
                }

                MessageBox.Show("Vehicle No. and DL Order No. updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh the grid.
                LoadData(dtpfdate.Value.Date);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating Vehicle/DL Order No.: " + ex.Message, "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridView1_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string columnName = dataGridView1.Columns[e.ColumnIndex].Name;

            var data = uspGetCustomerVehicleDetailinSalesorderResultBindingSource.DataSource as List<usp_GetCustomerVehicleDetailinSalesorderResult>;

            if (data == null || !data.Any())
                return;

            if (columnName == "ledaddress2DataGridViewTextBoxColumn")
            {
                if (cityAscending)
                {
                    data = data.OrderBy(x => x.led_address2).ToList();
                }
                else
                {
                    data = data.OrderByDescending(x => x.led_address2).ToList();
                }

                cityAscending = !cityAscending;
            }
            else if (columnName == "lednameDataGridViewTextBoxColumn")
            {
                if (customerAscending)
                {
                    data = data.OrderBy(x => x.led_name).ToList();
                }
                else
                {
                    data = data.OrderByDescending(x => x.led_name).ToList();
                }

                customerAscending = !customerAscending;
            }
            else
            {
                return;
            }

            uspGetCustomerVehicleDetailinSalesorderResultBindingSource.DataSource = data;
        }

        private Timer dateChangeTimer;

        private void dtpfdate_ValueChanged(object sender, EventArgs e)
        {
            if (dateChangeTimer != null) 
                
                dateChangeTimer.Stop();

            dateChangeTimer = new Timer();
            dateChangeTimer.Interval = 300; // 300 ms delay
            dateChangeTimer.Tick += (s, args) =>
            {
                dateChangeTimer.Stop();
                LoadData(dtpfdate.Value.Date);
            };
            dateChangeTimer.Start();
        }

        private void dtpfdate_CloseUp(object sender, EventArgs e)
        {
            if (dtpfdate.Value == DateTime.MinValue) return;

            LoadData(dtpfdate.Value.Date);
        }

        private void dtpfdate_KeyDown(object sender, KeyEventArgs e)
        {
            if (dtpfdate.Value == DateTime.MinValue) return;

            LoadData(dtpfdate.Value.Date);
            if (dataGridView1.Rows.Count > 0 && !dataGridView1.Rows[0].IsNewRow)
            {
                dataGridView1.CurrentCell = dataGridView1.Rows[0].Cells["update_vh_number"];
                dataGridView1.BeginEdit(true);
            }

            e.Handled = true;
        }

        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 0)
            {
                e.PaintBackground(e.CellBounds, true);

                bool isChecked = Convert.ToBoolean(dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value ?? false);

                int checkboxSize = 45;

                int x = e.CellBounds.X + (e.CellBounds.Width - checkboxSize) / 2;
                int y = e.CellBounds.Y + (e.CellBounds.Height - checkboxSize) / 2;

                Rectangle rect = new Rectangle(x, y, checkboxSize, checkboxSize);

                bool isReadOnly = dataGridView1.Rows[e.RowIndex].Cells["Select"].ReadOnly;

                // Draw checkbox background
                using (Brush brush = new SolidBrush(isReadOnly ? Color.FromArgb(0, 120, 215) : Color.White))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }

                // Draw checkbox border
                using (Pen pen = new Pen(isReadOnly ? Color.FromArgb(0, 120, 215) : Color.Black, 2))
                {
                    e.Graphics.DrawRectangle(pen, rect);
                }

                // Draw check mark only for enabled checked rows
                if (isChecked && !isReadOnly)
                {
                    using (Pen checkPen = new Pen(Color.Black, 3))
                    {
                        checkPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                        checkPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

                        e.Graphics.DrawLines(checkPen, new Point[]
                        {
                            new Point(x + 5, y + 12),
                            new Point(x + 10, y + 18),
                            new Point(x + 19, y + 6)
                        });
                    }
                }

                e.Handled = true;
            }
        }




        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Select DL No workflow - Ledger update only.
                if (checkBox1.Checked)
                {
                    UpdateSelectedLedgersOnly();
                    return;
                }

                dataGridView1.EndEdit();

                // 1. Get only checked rows.
                var selectedRows = dataGridView1.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow && r.Cells["Select"].Value != null && Convert.ToBoolean(r.Cells["Select"].Value)).ToList();

                if (selectedRows.Count == 0)
                {
                    MessageBox.Show("Please select at least one sales order.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }               

                // 3. Validate Vehicle selection.
                int selectedVehicleId;

                if (comboBox1.SelectedIndex < 0 || comboBox1.SelectedValue == null || !int.TryParse(Convert.ToString(comboBox1.SelectedValue), out selectedVehicleId) || selectedVehicleId <= 0 || string.Equals(comboBox1.Text.Trim(), "---Select---", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Please select a valid Vehicle No. before proceeding.", "Vehicle No. Required", MessageBoxButtons.OK,  MessageBoxIcon.Warning);
                    comboBox1.Focus();
                    return;
                }

                // Validate DL Order No for all selected Sales Orders.
                var missingDLOrderRows = selectedRows.Where(row => string.IsNullOrWhiteSpace(Convert.ToString(row.Cells["update_led_deliveryorder"].Value))).ToList();

                if (missingDLOrderRows.Any())
                {
                    var missingOrders = missingDLOrderRows.Select(row => Convert.ToString(row.Cells["lednameDataGridViewTextBoxColumn"].Value)
                    );

                    MessageBox.Show("Please enter Update DL Order No for selected Sales Orders.\n\n" + "Customer/Ledger Name:\n" + string.Join("\n", missingOrders), "DL Order No Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    return;
                }

                // 2. Check Tally connection.
                string tallyError;

                if (!frmSales.TallyHelper.IsTallyConnected(out tallyError))
                {
                    MessageBox.Show("Unable to connect to Tally.\n\n" + "Please check whether Tally is running and the HTTP service is enabled.\n\n" + "Error: " + tallyError, "Tally Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool updateVehicle = true;


                // 4. Confirm once.
                if (MessageBox.Show("Are you sure you want to update and convert the selected Sales Orders?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                // 5. Initial validation.
                var eligibleRows = new List<DataGridViewRow>();
                var selectedSoIds = new List<int>();

                int alreadyConvertedCount = 0;
                int notFoundCount = 0;
                int insufficientStockCount = 0;
                int convertedCount = 0;

                var insufficientStockMessages = new List<string>();

                using (var checkContext = new InventoryDataContext())
                {
                    foreach (DataGridViewRow row in selectedRows)
                    {
                        int soId = Convert.ToInt32(row.Cells["soidDataGridViewTextBoxColumn"].Value);

                        var salesOrder = checkContext.usp_salesorderSelect(soId, null, null, null, null, null).FirstOrDefault();

                        if (salesOrder == null)
                        {
                            notFoundCount++;
                            continue;
                        }

                        // Skip already converted Sales Orders.
                        if (salesOrder.so_isclose == true)
                        {
                            alreadyConvertedCount++;
                            continue;
                        }

                        // 6. Validate stock BEFORE updating vehicle/delivery details.
                        var orderDetails = checkContext.usp_salesorderdetailsSelect(soId, null, null, null, null, null).ToList();

                        if (orderDetails == null || !orderDetails.Any())
                        {
                            insufficientStockCount++;

                            insufficientStockMessages.Add("Sales Order ID: " + soId + " - No Sales Order items found.");
                            continue;
                        }

                        var lowStockItems = new List<string>();

                        foreach (var item in orderDetails)
                        {
                            decimal requiredQty = item.cat_id == 39 ? item.od_unitvalue : item.od_qty;

                            decimal availableStock = checkContext.usp_stockSelect( item.item_id, null, null, null, null).FirstOrDefault()?.stock ?? 0m;

                            if (availableStock < requiredQty)
                            {
                                string itemName = item.item_name ?? "Unknown Item";

                                lowStockItems.Add(itemName + " (Available: " + availableStock + ", Required: " + requiredQty + ")");
                            }
                        }

                        // Skip the complete Sales Order if any item has insufficient stock.
                        if (lowStockItems.Any())
                        {
                            insufficientStockCount++;

                            insufficientStockMessages.Add("Sales Order ID: " + soId + "\n" + string.Join("\n", lowStockItems));
                            continue;
                        }

                        // Only stock-valid Sales Orders are eligible.
                        eligibleRows.Add(row);
                        selectedSoIds.Add(soId);
                    }
                }

                // 7. Stop if no stock-valid Sales Orders exist.
                if (eligibleRows.Count == 0)
                {
                    string noEligibleSummary = "No Sales Orders are eligible for processing.\n\n" + "Already Converted: " + alreadyConvertedCount + "\n" + "Not Found: " + notFoundCount + "\n" + "Insufficient Stock / Invalid Orders: " + insufficientStockCount;

                    if (insufficientStockMessages.Count > 0)
                    {
                        noEligibleSummary += "\n\nStock / Order Details:\n\n" + string.Join("\n\n", insufficientStockMessages);
                    }

                    MessageBox.Show(noEligibleSummary, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData(dtpfdate.Value.Date);
                    return;
                }

                // 8. Update Vehicle and Delivery Order ONLY for stock-valid orders.
                using (var inventoryDataContext = new InventoryDataContext())
                {
                    var selectedVehicle = inventoryDataContext.vehicles
                        .SingleOrDefault(v => v.vh_id == selectedVehicleId);

                    if (selectedVehicle == null)
                    {
                        MessageBox.Show("Selected vehicle could not be found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    foreach (DataGridViewRow row in eligibleRows)
                    {
                        int ledgerId = Convert.ToInt32(row.Cells["ledidDataGridViewTextBoxColumn"].Value);

                        string newDeliveryOrder = Convert.ToString( row.Cells["update_led_deliveryorder"].Value) ?? "";

                        var ledgermaster = inventoryDataContext.ledgermasters.SingleOrDefault(l => l.led_id == ledgerId);

                        if (ledgermaster == null)
                        {
                            continue;
                        }

                        // Update Vehicle.
                        if (updateVehicle)
                        {
                            ledgermaster.vh_id = selectedVehicleId;
                            ledgermaster.led_vehicleno = selectedVehicle.vh_number;
                        }

                        // Update Delivery Order independently.
                        if (!string.IsNullOrWhiteSpace(newDeliveryOrder))
                        {
                            ledgermaster.led_deliveryorder = newDeliveryOrder;
                        }

                        // Existing stored procedure call.
                        inventoryDataContext.usp_ledgermasterUpdate(
                            ledgerId,
                            ledgermaster.led_agid,
                            ledgermaster.led_accountcode,
                            ledgermaster.led_accounttype,
                            ledgermaster.led_name,
                            ledgermaster.led_stlname,
                            ledgermaster.led_address,
                            ledgermaster.led_address1,
                            ledgermaster.led_shippingaddress1,
                            ledgermaster.led_shippingaddress2,
                            ledgermaster.led_address2,
                            ledgermaster.led_state,
                            ledgermaster.led_tname,
                            ledgermaster.led_taddress,
                            ledgermaster.led_taddress1,
                            ledgermaster.led_taddress2,
                            ledgermaster.led_pincode,
                            ledgermaster.led_transport,
                            ledgermaster.led_ownerphone,
                            ledgermaster.led_ownername,
                            ledgermaster.led_managername,
                            ledgermaster.led_managerphone,
                            ledgermaster.led_deliveryorder,
                            ledgermaster.led_vehicleno,
                            ledgermaster.led_tin,
                            ledgermaster.led_isfreight,
                            ledgermaster.led_check,
                            ledgermaster.led_cst,
                            ledgermaster.led_refno,
                            global.ucode,
                            global.comid,
                            ledgermaster.rt_id,
                            ledgermaster.vh_id,
                            global.sysdate,
                            ledgermaster.led_ratetype,
                            ledgermaster.led_disper
                        );
                    }
                }

                // 9. Convert ONLY stock-valid Sales Orders and import into Tally.
                int tallyCreatedCount = 0;
                int tallyAlteredCount = 0;
                int tallyFailedCount = 0;

                List<string> tallyErrorMessages = new List<string>();

                foreach (int soId in selectedSoIds)
                {
                    try
                    {
                        bool converted =_salesOrderForm.ConvertSalesOrderDirectToInvoice(soId, false);

                        if (converted)
                        {
                            convertedCount++;

                            TallyImportResult tallyResult = ImportConvertedSalesOrderToTally(soId);

                            tallyCreatedCount += tallyResult.Created;
                            tallyAlteredCount += tallyResult.Altered;
                            tallyFailedCount += tallyResult.Failed;

                            tallyErrorMessages.AddRange(tallyResult.ErrorMessages);
                        }
                        else
                        {
                            tallyErrorMessages.Add("Sales Order ID: " + soId + " - Sales Order conversion was unsuccessful.");
                        }
                    }
                    catch (Exception ex)
                    {
                        tallyFailedCount++;

                        tallyErrorMessages.Add("Sales Order ID: " + soId + " - Conversion/Tally Error: " + ex.Message);
                    }
                }

                // 10. Build final summary.
                string summary = "Vehicle Update & Tally Import Completed!\n\n" + "Sales Orders Converted: " + convertedCount + "\n" + "Already Converted: " + alreadyConvertedCount + "\n" + "Not Found: " + notFoundCount + "\n" + "Skipped (Insufficient Stock / Invalid): " + insufficientStockCount + "\n\n" + "Tally Import Summary:\n" + "Created: " + tallyCreatedCount + "\n" + "Altered: " + tallyAlteredCount + "\n" + "Failed: " + tallyFailedCount;

                // Add insufficient stock details.
                if (insufficientStockMessages.Count > 0)
                {
                    summary +="\n\nSkipped Sales Orders - Stock / Order Details:\n\n" + string.Join("\n\n", insufficientStockMessages);
                }

                // Add Tally or conversion error details.
                if (tallyErrorMessages.Count > 0)
                {
                    summary +="\n\nConversion / Tally Error Details:\n\n" + string.Join("\n\n", tallyErrorMessages);
                }

                MessageBox.Show(summary, "Vehicle Update & Tally Import Status", MessageBoxButtons.OK, tallyFailedCount > 0 || insufficientStockCount > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

                // 11. Refresh.
                LoadData(dtpfdate.Value.Date);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void UpdateSelectedLedgersOnly()
        {
            try
            {
                dataGridView1.EndEdit();
                uspGetCustomerVehicleDetailinSalesorderResultBindingSource.EndEdit();

                // 1. Get selected records.
                var selectedRows = dataGridView1.Rows
                    .Cast<DataGridViewRow>()
                    .Where(r => !r.IsNewRow &&
                        r.Cells["Select"].Value != null &&
                        Convert.ToBoolean(r.Cells["Select"].Value))
                    .ToList();

                if (selectedRows.Count == 0)
                {
                    MessageBox.Show(
                        "Please select at least one record.",
                        "Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // 2. Validate Vehicle No.
                int selectedVehicleId;

                if (comboBox1.SelectedIndex < 0 ||
                    comboBox1.SelectedValue == null ||
                    !int.TryParse(Convert.ToString(comboBox1.SelectedValue),
                        out selectedVehicleId) ||
                    selectedVehicleId <= 0 ||
                    string.Equals(comboBox1.Text.Trim(),
                        "---Select---", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "Please select a valid Vehicle No.",
                        "Vehicle No. Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    comboBox1.Focus();
                    return;
                }

                // 3. Validate DL Order No. for all selected records.
                var missingDLRows = selectedRows
                    .Where(row => string.IsNullOrWhiteSpace(
                        Convert.ToString(
                            row.Cells["update_led_deliveryorder"].Value)))
                    .ToList();

                if (missingDLRows.Any())
                {
                    var missingCustomers = missingDLRows.Select(row =>
                        Convert.ToString(
                            row.Cells["lednameDataGridViewTextBoxColumn"].Value));

                    MessageBox.Show(
                        "Please enter Update DL Order No. for all selected records.\n\n" +
                        "Customer Names:\n" +
                        string.Join("\n", missingCustomers),
                        "DL Order No. Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // 4. Confirm update.
                if (MessageBox.Show(
                    "Are you sure you want to update Vehicle No. and DL Order No. " +
                    "for " + selectedRows.Count + " selected records?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                int updatedCount = 0;
                int failedCount = 0;
                List<string> errorMessages = new List<string>();

                using (var db = new InventoryDataContext())
                {
                    // Get selected vehicle.
                    var selectedVehicle = db.vehicles
                        .SingleOrDefault(v => v.vh_id == selectedVehicleId);

                    if (selectedVehicle == null)
                    {
                        MessageBox.Show(
                            "Selected Vehicle No. was not found.",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    // 5. Update Ledger records only.
                    foreach (DataGridViewRow row in selectedRows)
                    {
                        try
                        {
                            int ledgerId = Convert.ToInt32(
                                row.Cells["ledidDataGridViewTextBoxColumn"].Value);

                            string deliveryOrder = Convert.ToString(
                                row.Cells["update_led_deliveryorder"].Value).Trim();

                            var ledger = db.ledgermasters
                                .SingleOrDefault(l => l.led_id == ledgerId);

                            if (ledger == null)
                            {
                                failedCount++;
                                errorMessages.Add(
                                    "Ledger ID: " + ledgerId + " - Record not found.");
                                continue;
                            }

                            // Update Vehicle No.
                            ledger.vh_id = selectedVehicleId;
                            ledger.led_vehicleno = selectedVehicle.vh_number;

                            // Update DL Order No.
                            ledger.led_deliveryorder = deliveryOrder;

                            // Existing Ledger update stored procedure.
                            db.usp_ledgermasterUpdate(
                                ledgerId,
                                ledger.led_agid,
                                ledger.led_accountcode,
                                ledger.led_accounttype,
                                ledger.led_name,
                                ledger.led_stlname,
                                ledger.led_address,
                                ledger.led_address1,
                                ledger.led_shippingaddress1,
                                ledger.led_shippingaddress2,
                                ledger.led_address2,
                                ledger.led_state,
                                ledger.led_tname,
                                ledger.led_taddress,
                                ledger.led_taddress1,
                                ledger.led_taddress2,
                                ledger.led_pincode,
                                ledger.led_transport,
                                ledger.led_ownerphone,
                                ledger.led_ownername,
                                ledger.led_managername,
                                ledger.led_managerphone,
                                ledger.led_deliveryorder,
                                ledger.led_vehicleno,
                                ledger.led_tin,
                                ledger.led_isfreight,
                                ledger.led_check,
                                ledger.led_cst,
                                ledger.led_refno,
                                global.ucode,
                                global.comid,
                                ledger.rt_id,
                                ledger.vh_id,
                                global.sysdate,
                                ledger.led_ratetype,
                                ledger.led_disper
                            );

                            updatedCount++;
                        }
                        catch (Exception ex)
                        {
                            failedCount++;

                            errorMessages.Add(
                                "Customer: " +
                                Convert.ToString(
                                    row.Cells["lednameDataGridViewTextBoxColumn"].Value) +
                                " - " + ex.Message);
                        }
                    }
                }

                // 6. Display update summary.
                string summary =
                    "Ledger Update Completed!\n\n" +
                    "Total Selected: " + selectedRows.Count + "\n" +
                    "Successfully Updated: " + updatedCount + "\n" +
                    "Failed: " + failedCount;

                if (errorMessages.Count > 0)
                {
                    summary += "\n\nError Details:\n" +
                        string.Join("\n", errorMessages);
                }

                MessageBox.Show(
                    summary,
                    "Ledger Update Status",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // 7. Refresh grid.
                LoadData(dtpfdate.Value.Date);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ledger update failed: " + ex.Message,
                    "Update Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        private TallyImportResult ImportConvertedSalesOrderToTally(int soId)
        {
            TallyImportResult result = new TallyImportResult();

            using (var db = new InventoryDataContext())
            {
                try
                {
                    var invoiceIds = db.salesmasters.Where(s => s.so_id == soId && s.sm_isdraft == true).Select(s => s.sm_id).ToList();

                    if (invoiceIds.Count == 0)
                    {
                        result.Failed++;
                        result.ErrorMessages.Add("Sales Order ID: " + soId + " - Invoice not found.");
                        return result;
                    }

                    foreach (int smId in invoiceIds)
                    {
                        try
                        {
                            var storedMaster = db.salesmasters.FirstOrDefault(s => s.sm_id == smId);

                            if (storedMaster == null)
                            {
                                result.Failed++;
                                result.ErrorMessages.Add("Sales Order ID: " + soId + ", Invoice ID: " + smId + " - Invoice master not found.");
                                continue;
                            }

                            if (storedMaster.sm_isimport == true)
                            {
                                continue;
                            }

                            var salesMaster = db.usp_salesmasterSelect(smId, null, null, null, null, null, null).FirstOrDefault(x => x.sm_isdraft == true);

                            if (salesMaster == null)
                            {
                                result.Failed++;
                                result.ErrorMessages.Add("Sales Order ID: " + soId + ", Invoice ID: " + smId + " - Invoice master could not be retrieved.");
                                continue;
                            }

                            var salesDetails = db.usp_salesdetailsSelect(smId, null, null, null, null, null, null).ToList();

                            if (salesDetails.Count == 0)
                            {
                                result.Failed++;
                                result.ErrorMessages.Add("Sales Order ID: " + soId + ", Invoice ID: " + smId + " - Invoice details not found.");
                                continue;
                            }

                            string tallyXml = frmSales.TallyHelper.BuildSalesVoucherXml(salesMaster, salesDetails);                           


                            if (string.IsNullOrWhiteSpace(tallyXml))
                            {
                                result.Failed++;
                                result.ErrorMessages.Add("Sales Order ID: " + soId + ", Invoice ID: " + smId + " - Tally XML generation failed.");
                                continue;
                            }

                            string response = frmSales.TallyHelper.SendToTallySilent(tallyXml);

                            if (string.IsNullOrWhiteSpace(response))
                            {
                                result.Failed++;
                                result.ErrorMessages.Add("Sales Order ID: " + soId + ", Invoice ID: " + smId + " - Empty response from Tally.");
                                continue;
                            }

                            if (storedMaster != null)
                            {
                                db.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, storedMaster);
                            }

                            if (response.StartsWith("ERROR:"))
                            {
                                result.Failed++;
                                result.ErrorMessages.Add("Sales Order ID: " + soId + ", Invoice ID: " + smId + " - " + response);
                                continue;
                            }

                            if (response.Contains("<LINEERROR>"))
                            {
                                result.Failed++;

                                string lineError = response;

                                var match = System.Text.RegularExpressions.Regex.Match(response, @"<LINEERROR>(.*?)</LINEERROR>", System.Text.RegularExpressions.RegexOptions.Singleline);

                                if (match.Success)
                                {
                                    lineError = System.Net.WebUtility.HtmlDecode(match.Groups[1].Value.Trim());
                                }

                                result.ErrorMessages.Add("Sales Order ID: " + soId + ", Invoice ID: " + smId + " - Tally Error: " + lineError);
                                continue;
                            }

                            if (response.Contains("<CREATED>1</CREATED>"))
                            {
                                result.Created++;                                

                                db.usp_salesmasterUpdate(storedMaster.sm_id, storedMaster.sm_bookno, storedMaster.sm_refno, storedMaster.sm_date, storedMaster.led_id, storedMaster.sm_totqty, storedMaster.sm_totamount, storedMaster.sm_itemcount, storedMaster.sm_profit, storedMaster.sm_disamount, storedMaster.sm_taxamount, storedMaster.sm_taxpercentage, storedMaster.sm_packingcharge, storedMaster.sm_netamount, storedMaster.sm_received, storedMaster.sm_paidcommission, storedMaster.sm_paidpacking, storedMaster.sm_roundamount, storedMaster.sm_iscommissionclose, storedMaster.sm_ispackingclose, global.ucode, global.sysdate, storedMaster.sm_desc, storedMaster.sm_isclose, storedMaster.sm_isdraft, storedMaster.so_id, storedMaster.com_id, storedMaster.sm_istaxable, true, storedMaster.sm_guid, storedMaster.sm_agid);

                                continue;
                            }

                            if (response.Contains("<ALTERED>1</ALTERED>"))
                            {
                                result.Altered++;

                                db.usp_salesmasterUpdate(storedMaster.sm_id, storedMaster.sm_bookno, storedMaster.sm_refno, storedMaster.sm_date, storedMaster.led_id, storedMaster.sm_totqty, storedMaster.sm_totamount, storedMaster.sm_itemcount, storedMaster.sm_profit, storedMaster.sm_disamount, storedMaster.sm_taxamount, storedMaster.sm_taxpercentage, storedMaster.sm_packingcharge, storedMaster.sm_netamount, storedMaster.sm_received, storedMaster.sm_paidcommission, storedMaster.sm_paidpacking, storedMaster.sm_roundamount, storedMaster.sm_iscommissionclose, storedMaster.sm_ispackingclose, global.ucode, global.sysdate, storedMaster.sm_desc, storedMaster.sm_isclose, storedMaster.sm_isdraft, storedMaster.so_id, storedMaster.com_id, storedMaster.sm_istaxable, true, storedMaster.sm_guid, storedMaster.sm_agid);

                                continue;
                            }

                            result.Failed++;
                            result.ErrorMessages.Add("Sales Order ID: " + soId + ", Invoice ID: " + smId + " - Unexpected Tally response: " + response);
                        }
                        catch (Exception ex)
                        {
                            result.Failed++;
                            result.ErrorMessages.Add("Sales Order ID: " + soId + ", Invoice ID: " + smId + " - " + ex.Message);
                        }
                    }
                }
                catch (Exception ex)
                {
                    result.Failed++;
                    result.ErrorMessages.Add("Sales Order ID: " + soId + " - " + ex.Message);
                }
            }

            return result;
        }






        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.dtpfdate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.soidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sodateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vhidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ledidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ledaddress2DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lednameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vhnumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.leddeliveryorderDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.update_vh_number = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.vehicleBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.update_led_deliveryorder = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnUpdateVehicleNo = new System.Windows.Forms.DataGridViewButtonColumn();
            this.uspGetCustomerVehicleDetailinSalesorderResultBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.cmdUpdate = new mylib.lightbutton();
            this.lightbutton1 = new mylib.lightbutton();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uspGetCustomerVehicleDetailinSalesorderResultBindingSource)).BeginInit();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.dataGridView1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1409, 701);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.tableLayoutPanel2.ColumnCount = 5;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 168F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 586F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 376F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.dtpfdate, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.checkBox1, 3, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1403, 44);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // dtpfdate
            // 
            this.dtpfdate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dtpfdate.CalendarFont = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpfdate.CustomFormat = "dd-MM-yyyy";
            this.dtpfdate.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold);
            this.dtpfdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpfdate.Location = new System.Drawing.Point(175, 9);
            this.dtpfdate.Margin = new System.Windows.Forms.Padding(5);
            this.dtpfdate.Name = "dtpfdate";
            this.dtpfdate.Size = new System.Drawing.Size(158, 26);
            this.dtpfdate.TabIndex = 1;
            this.dtpfdate.CloseUp += new System.EventHandler(this.dtpfdate_CloseUp);
            this.dtpfdate.ValueChanged += new System.EventHandler(this.dtpfdate_ValueChanged);
            this.dtpfdate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpfdate_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(100)))), ((int)(((byte)(151)))));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 44);
            this.label1.TabIndex = 0;
            this.label1.Text = "Filter by Date";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // checkBox1
            // 
            this.checkBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(927, 3);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(370, 38);
            this.checkBox1.TabIndex = 2;
            this.checkBox1.Text = "Update Only Ledger";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.soidDataGridViewTextBoxColumn,
            this.sodateDataGridViewTextBoxColumn,
            this.vhidDataGridViewTextBoxColumn,
            this.ledidDataGridViewTextBoxColumn,
            this.Select,
            this.ledaddress2DataGridViewTextBoxColumn,
            this.lednameDataGridViewTextBoxColumn,
            this.vhnumberDataGridViewTextBoxColumn,
            this.leddeliveryorderDataGridViewTextBoxColumn,
            this.update_vh_number,
            this.update_led_deliveryorder,
            this.btnUpdateVehicleNo});
            this.dataGridView1.DataSource = this.uspGetCustomerVehicleDetailinSalesorderResultBindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dataGridView1.Location = new System.Drawing.Point(3, 53);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(100)))), ((int)(((byte)(151)))));
            this.dataGridView1.RowTemplate.Height = 30;
            this.dataGridView1.Size = new System.Drawing.Size(1403, 587);
            this.dataGridView1.TabIndex = 1;
            // 
            // soidDataGridViewTextBoxColumn
            // 
            this.soidDataGridViewTextBoxColumn.DataPropertyName = "so_id";
            this.soidDataGridViewTextBoxColumn.HeaderText = "so_id";
            this.soidDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.soidDataGridViewTextBoxColumn.Name = "soidDataGridViewTextBoxColumn";
            this.soidDataGridViewTextBoxColumn.Visible = false;
            this.soidDataGridViewTextBoxColumn.Width = 150;
            // 
            // sodateDataGridViewTextBoxColumn
            // 
            this.sodateDataGridViewTextBoxColumn.DataPropertyName = "so_date";
            this.sodateDataGridViewTextBoxColumn.HeaderText = "so_date";
            this.sodateDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.sodateDataGridViewTextBoxColumn.Name = "sodateDataGridViewTextBoxColumn";
            this.sodateDataGridViewTextBoxColumn.Visible = false;
            this.sodateDataGridViewTextBoxColumn.Width = 150;
            // 
            // vhidDataGridViewTextBoxColumn
            // 
            this.vhidDataGridViewTextBoxColumn.DataPropertyName = "vh_id";
            this.vhidDataGridViewTextBoxColumn.HeaderText = "vh_id";
            this.vhidDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.vhidDataGridViewTextBoxColumn.Name = "vhidDataGridViewTextBoxColumn";
            this.vhidDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.vhidDataGridViewTextBoxColumn.Visible = false;
            this.vhidDataGridViewTextBoxColumn.Width = 150;
            // 
            // ledidDataGridViewTextBoxColumn
            // 
            this.ledidDataGridViewTextBoxColumn.DataPropertyName = "led_id";
            this.ledidDataGridViewTextBoxColumn.HeaderText = "led_id";
            this.ledidDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.ledidDataGridViewTextBoxColumn.Name = "ledidDataGridViewTextBoxColumn";
            this.ledidDataGridViewTextBoxColumn.ReadOnly = true;
            this.ledidDataGridViewTextBoxColumn.Visible = false;
            this.ledidDataGridViewTextBoxColumn.Width = 150;
            // 
            // Select
            // 
            this.Select.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Select.FalseValue = false;
            this.Select.HeaderText = "Select";
            this.Select.IndeterminateValue = false;
            this.Select.MinimumWidth = 8;
            this.Select.Name = "Select";
            this.Select.TrueValue = true;
            // 
            // ledaddress2DataGridViewTextBoxColumn
            // 
            this.ledaddress2DataGridViewTextBoxColumn.DataPropertyName = "led_address2";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.ledaddress2DataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle1;
            this.ledaddress2DataGridViewTextBoxColumn.HeaderText = "City";
            this.ledaddress2DataGridViewTextBoxColumn.MinimumWidth = 8;
            this.ledaddress2DataGridViewTextBoxColumn.Name = "ledaddress2DataGridViewTextBoxColumn";
            this.ledaddress2DataGridViewTextBoxColumn.ReadOnly = true;
            this.ledaddress2DataGridViewTextBoxColumn.Width = 150;
            // 
            // lednameDataGridViewTextBoxColumn
            // 
            this.lednameDataGridViewTextBoxColumn.DataPropertyName = "led_name";
            this.lednameDataGridViewTextBoxColumn.HeaderText = "Customer";
            this.lednameDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.lednameDataGridViewTextBoxColumn.Name = "lednameDataGridViewTextBoxColumn";
            this.lednameDataGridViewTextBoxColumn.ReadOnly = true;
            this.lednameDataGridViewTextBoxColumn.Width = 300;
            // 
            // vhnumberDataGridViewTextBoxColumn
            // 
            this.vhnumberDataGridViewTextBoxColumn.DataPropertyName = "vh_number";
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.vhnumberDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            this.vhnumberDataGridViewTextBoxColumn.HeaderText = "Vehicle No.";
            this.vhnumberDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.vhnumberDataGridViewTextBoxColumn.Name = "vhnumberDataGridViewTextBoxColumn";
            this.vhnumberDataGridViewTextBoxColumn.ReadOnly = true;
            this.vhnumberDataGridViewTextBoxColumn.Width = 200;
            // 
            // leddeliveryorderDataGridViewTextBoxColumn
            // 
            this.leddeliveryorderDataGridViewTextBoxColumn.DataPropertyName = "led_deliveryorder";
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.leddeliveryorderDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle3;
            this.leddeliveryorderDataGridViewTextBoxColumn.HeaderText = "Delivery Order";
            this.leddeliveryorderDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.leddeliveryorderDataGridViewTextBoxColumn.Name = "leddeliveryorderDataGridViewTextBoxColumn";
            this.leddeliveryorderDataGridViewTextBoxColumn.ReadOnly = true;
            this.leddeliveryorderDataGridViewTextBoxColumn.Width = 150;
            // 
            // update_vh_number
            // 
            this.update_vh_number.DataPropertyName = "vh_id";
            this.update_vh_number.DataSource = this.vehicleBindingSource;
            this.update_vh_number.DisplayMember = "vh_number";
            this.update_vh_number.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.update_vh_number.HeaderText = "update Vehicle No.";
            this.update_vh_number.MinimumWidth = 8;
            this.update_vh_number.Name = "update_vh_number";
            this.update_vh_number.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.update_vh_number.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.update_vh_number.ValueMember = "vh_id";
            this.update_vh_number.Width = 200;
            // 
            // vehicleBindingSource
            // 
            this.vehicleBindingSource.DataSource = typeof(standard.classes.vehicle);
            // 
            // update_led_deliveryorder
            // 
            this.update_led_deliveryorder.DataPropertyName = "Update Delivery No";
            this.update_led_deliveryorder.HeaderText = "Update DL Order No.";
            this.update_led_deliveryorder.MinimumWidth = 8;
            this.update_led_deliveryorder.Name = "update_led_deliveryorder";
            this.update_led_deliveryorder.Width = 200;
            // 
            // btnUpdateVehicleNo
            // 
            this.btnUpdateVehicleNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.btnUpdateVehicleNo.HeaderText = "Update VL No";
            this.btnUpdateVehicleNo.MinimumWidth = 8;
            this.btnUpdateVehicleNo.Name = "btnUpdateVehicleNo";
            this.btnUpdateVehicleNo.ReadOnly = true;
            this.btnUpdateVehicleNo.Text = "Update";
            this.btnUpdateVehicleNo.UseColumnTextForButtonValue = true;
            this.btnUpdateVehicleNo.Width = 119;
            // 
            // uspGetCustomerVehicleDetailinSalesorderResultBindingSource
            // 
            this.uspGetCustomerVehicleDetailinSalesorderResultBindingSource.DataSource = typeof(standard.classes.usp_GetCustomerVehicleDetailinSalesorderResult);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.tableLayoutPanel3.ColumnCount = 4;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 213F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 143F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Controls.Add(this.cmdUpdate, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.lightbutton1, 3, 0);
            this.tableLayoutPanel3.Controls.Add(this.comboBox1, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Left;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 646);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(1403, 52);
            this.tableLayoutPanel3.TabIndex = 2;
            // 
            // cmdUpdate
            // 
            this.cmdUpdate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmdUpdate.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold);
            this.cmdUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(66)))), ((int)(((byte)(122)))));
            this.cmdUpdate.Location = new System.Drawing.Point(1125, 7);
            this.cmdUpdate.Margin = new System.Windows.Forms.Padding(5, 7, 5, 7);
            this.cmdUpdate.Name = "cmdUpdate";
            this.cmdUpdate.Size = new System.Drawing.Size(130, 38);
            this.cmdUpdate.TabIndex = 1;
            this.cmdUpdate.Text = "&Update";
            this.cmdUpdate.UseVisualStyleBackColor = true;
            this.cmdUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // lightbutton1
            // 
            this.lightbutton1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lightbutton1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold);
            this.lightbutton1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(66)))), ((int)(((byte)(122)))));
            this.lightbutton1.Location = new System.Drawing.Point(1265, 7);
            this.lightbutton1.Margin = new System.Windows.Forms.Padding(5, 7, 5, 7);
            this.lightbutton1.Name = "lightbutton1";
            this.lightbutton1.Size = new System.Drawing.Size(133, 38);
            this.lightbutton1.TabIndex = 2;
            this.lightbutton1.Text = "&Close";
            this.lightbutton1.UseVisualStyleBackColor = true;
            this.lightbutton1.Click += new System.EventHandler(this.lightbutton1_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBox1.BackColor = System.Drawing.SystemColors.Window;
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.ForeColor = System.Drawing.SystemColors.GrayText;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(910, 3);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(207, 33);
            this.comboBox1.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(100)))), ((int)(((byte)(151)))));
            this.label2.Location = new System.Drawing.Point(718, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(186, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "Update Vehicle No";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmCustomerVehicle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.ClientSize = new System.Drawing.Size(1409, 701);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmCustomerVehicle";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Customer Vehicle Details";
            this.Load += new System.EventHandler(this.frmItemlist_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uspGetCustomerVehicleDetailinSalesorderResultBindingSource)).EndInit();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.ResumeLayout(false);

        }

        private void lightbutton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
