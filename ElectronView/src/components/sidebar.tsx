import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import {  Menu } from 'antd';
import { AimOutlined, DeploymentUnitOutlined } from '@ant-design/icons';
import './sidebar.module.css'

const items = [
    {
      label: (
        <Link to="/">Hello1</Link>
      ),
      icon: <AimOutlined />,
      key: 'hello1',
    },
    {
      label: (
        <Link to="/hello">Hello2</Link>
      ),
      icon: <DeploymentUnitOutlined />,
      key: 'hello2',
    },
  ];

export default function Sidebar() {
    const [current, setCurrent] = useState('mail');
    return (
        <Menu selectedKeys={[current]} theme="light" mode="inline" items={items} />
    );
}