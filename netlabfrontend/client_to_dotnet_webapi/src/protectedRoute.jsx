import { Navigate } from "react-router-dom";

function ProtectedRoute({children}) {
        if(sessionStorage.getItem("access_token")!=null)
        {
            return <>{children}</>;
        }
        else
        {
            return <Navigate to={"/login"} replace="true"/>
        }
}

export default ProtectedRoute;