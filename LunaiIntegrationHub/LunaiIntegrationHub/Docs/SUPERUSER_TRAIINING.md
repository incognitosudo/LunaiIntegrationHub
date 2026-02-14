Lunai Ops Reporting – Superuser Guide (Project 4)
Purpose: Ensure consistent reporting and validated data for appointments and inventory.

Daily workflow

Enter/Update appointments in the source system.

Run validation: EXEC dbo.sp_DataQualityChecks;

If results return rows ? resolve issues before reporting.

Refresh Power BI dataset (pulls from reporting views).

Reporting views

v_AppointmentMonthly ? appointment trends + no-show counts

v_TopDiagnoses ? top conditions by volume

v_GenderCounts ? demographic split

v_InventoryLowStock ? reorder action list

Troubleshooting

Missing data in charts ? confirm data exists in base tables.

Validation shows issues ? fix source rows (diagnosis/status/patient link).

Inventory reorder list too large ? adjust ReorderPoint for items.