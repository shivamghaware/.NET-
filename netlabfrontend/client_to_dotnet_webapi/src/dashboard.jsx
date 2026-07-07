import axios from "axios";
import { useEffect, useState } from "react";
import '../node_modules/bootstrap/dist/css/bootstrap.min.css';

function Dashboard() 
{
   const [emp, setEmp ] =   useState({No: 0, Name: "", Address: ""})
   const [emps, setEmps] = useState([])
   var url = 
   "https://labdemo-dyfyatgshrc2aegx.canadacentral-01.azurewebsites.net/api/emps";
    
 const getData=()=>
   {
        var token = sessionStorage.getItem("access_token");
        axios.get(url, {headers: {Authorization : "bearer " + token}})
             .then((result)=>{ setEmps(result.data) })
             .catch((error)=>{ console.log(error); debugger })
   }

   useEffect(()=>{
        getData();
    }, []);

   return <>
            <div className="container">
                <div className="table-responsive">
                    <table className="table table-bordered text-center">
                    <thead>
                        <tr>
                        <th>No</th><th>Name</th><th>Address</th>
                        </tr>
                    </thead>
                    <tbody>
                        {
                            emps.map((e)=>{
                                return <tr key={e.No}>
                                            <td>{e.No}</td>
                                            <td>{e.Name}</td>
                                            <td>{e.Address}</td>
                                        </tr>
                            })
                        }
                    </tbody>
                </table>
                </div>
            </div>
           </>;
}

export default Dashboard;