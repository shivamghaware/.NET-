import axios from "axios";
import { useState } from "react";
import { replace, useNavigate } from "react-router-dom";

function Login() 
{
    const [credentials, setCredentials] =    useState({UserName: "", Password : ""})

    const OnTextChange = (args)=>{
        var copyOfCredentials = {...credentials};
        copyOfCredentials[args.target.name] = args.target.value;
        setCredentials(copyOfCredentials); 
    }
    const url = 
    "https://labdemo-dyfyatgshrc2aegx.canadacentral-01.azurewebsites.net/api/signin";
    
    const navigate = useNavigate();
    const SignIn = ()=>
    {
        axios.post(url, credentials).then((result)=>{
            sessionStorage.setItem("access_token", result.data.access_token);
            navigate("/home", { replace : true});
            
        }).catch((error)=>
            {
                debugger;
                console.log(error);
            });    
    }
    return (<>
                <h1>Login here</h1>
                <h2>UserName</h2>
                <input type="text" name="UserName" value={credentials.UserName} onChange={OnTextChange}></input>
                <hr></hr>
                 <h2>Password</h2>
                <input type="password" name="Password" value={credentials.Password} onChange={OnTextChange}></input>
  <hr></hr>
                <button onClick={SignIn}>Login</button>

           </>);
}
export default Login;