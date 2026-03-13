import { useEffect, useState } from 'react';
import {type Bowler} from './types/Bowler';
import {type Team} from './types/Team';

function BowlerList() {

    const [bowlers, setBowlers] = useState<Bowler[]>([]);
    const [teams, setTeams] = useState<Team[]>([]);
    
    useEffect(() => {
        const fetchbowlers = async () => {
        const response = await fetch("https://localhost:5000/BowlerLeague/bowlerinfo");
        const responses = await fetch("https://localhost:5000/BowlerLeague/teams");
        const bowlerData = await response.json();
        const teamData = await responses.json();
        setBowlers(bowlerData);
        setTeams(teamData);
    };
    fetchbowlers(); 
    },[]);
    

    

    return (
    <div className="container" style={{ padding: '20px' }}>
    <table>
        <thead>
            <tr>
                <th>Bowler Name:</th>
                <th>Team Name</th>
                <th>Address:</th>
                <th>City:</th>
                <th>State:</th>
                <th>Zip:</th>
                <th>Phone Number:</th>
            </tr>
        </thead>
        <tbody>
            {
            bowlers.map((b) => (
                <tr key={b.bowlerId}>
                    {/* Combines First, MI (with a period), and Last */}
                    <td>{`${b.bowlerFirstName} ${b.bowlerMiddleInit ? b.bowlerMiddleInit + '. ' : ''}${b.bowlerLastName}`}</td>
                    <td>{teams.find((t) => t.teamId === b.teamId)?.teamName}</td>
                    <td>{b.bowlerAddress}</td>
                    <td>{b.bowlerCity}</td>
                    <td>{b.bowlerState}</td>
                    <td>{b.bowlerZip}</td>
                    <td>{b.bowlerPhoneNumber}</td>
                </tr>
            ))}
        </tbody>
    </table>
    </div>

);
}

export default BowlerList;