
var dataTable;

$(document).ready(function() {
   var url = window.location.search;
   if(url.includes("approved")){
     LoadDataTable("approved");
   }
   else if(url.includes("readyforpickup")){
     LoadDataTable("readyforpickup");
   }
   else if(url.includes("cancelled")){
     LoadDataTable("cancelled");
   }
   else {
    LoadDataTable("all");
   }

});

function LoadDataTable(status) {
   dataTable = $('#MyTable').DataTable({
    order: [[0, 'desc']],
    ajax: { url: "/order/getall?status=" + status },
    columns: [
        { data: 'orderHeaderId', widht: "5%" },
        { data: 'email', widht: "25%" },
        { data: 'name', widht: "20%" },
        { data: 'phone', widht: "20%" },
        { data: 'orderStatus', widht: "15%" },
        { data: 'orderTotal', widht: "15%",render: DataTable.render.number( null, null, 2, '$' ) },
        { data: 'orderHeaderId', render: function(data) {
            return `<div class="w-75 btn-group" role="group">
                      <a href="/order/orderDetail?orderId=${data}" class="btn btn-primary mx-2">
                        <i class="bi bi-pencil-square"></i>
                      </a>
                   </div>`
        } }
     ] 
   })

}