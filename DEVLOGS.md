# Devlog
Keeping track of all the bugs I encounter while coding this project to learn and reflect from my mistakes in the future.<br>
## winForm Designer Error
<img width="653" height="245" alt="image" src="https://github.com/user-attachments/assets/d520edf1-6259-46c7-aa63-8bd4138c6d23" /><br>
This error came up after the renaming buttons for the Windows Form GUI: ```DepositBtn```.
<img width="543" height="463" alt="image" src="https://github.com/user-attachments/assets/a50f08ff-91f2-483d-a20d-b3050574d5f8" /><br>
I had to manually add '''private Button DepositBtn;''' to ```Form1.Designer.cs```. I'm not sure why it didn't populate upon adding the Deposit Button to the Windows Form GUI. All the other components were populated to Form 1 upon adding them to the WindowsForm.<br>
# Auto Size Columns
* Right click the Grid ```BankAccountsGrid```, and select ```Fill``` from the ```AutoSizeColumnsMode``` dropdown menu.
# Find and Replace - ALL FILES
```ctrl``` + ```shift``` + ```H```
